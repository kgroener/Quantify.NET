using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using Quantify.NET.Attributes;
using Quantify.NET.Extensions;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using static Quantify.NET.Quantities.Units.Base.Constants;

namespace Quantify.NET.Quantities.Units.Base
{
    public abstract record Unit<TUnit, TQuantity> : IUnit<TUnit, TQuantity>, ICompositeUnit<None, TUnit>
        where TQuantity : IQuantity<TQuantity, TUnit>,
        IQuantityMetadata<TQuantity, TUnit>
        where TUnit : Unit<TUnit, TQuantity>,
        IUnitMetadata<TUnit>,
        ICompositeUnit<None, TUnit>
    {
        private static readonly Lazy<TUnit[]> BaseUnits;

        // ReSharper disable once StaticMemberInGenericType
        private static readonly Lazy<(Type[] Types, MethodInfo[] TryParseMethods, MethodInfo CreateMethod)[]> Compositions;

        // ReSharper disable once StaticMemberInGenericType
        private static readonly Dictionary<string, (TUnit Unit, IUnit[] Components)> UnitComponents = new Dictionary<string, (TUnit Unit, IUnit[] Components)>();

        // ReSharper disable once StaticMemberInGenericType
        private static readonly Dictionary<(string, string), Func<double, double>> Conversions = new();

        static Unit()
        {
            BaseUnits = GenerateUnits();

            Compositions = new Lazy<(Type[] Types, MethodInfo[] TryParseMethods, MethodInfo CreateMethod)[]>(
                () => typeof(TUnit).GetInterfaces()
                    .Where(IsCompositeUnitType)
                    .Select(
                        i =>
                        {
                            Type[] types = i.GetGenericArguments();
                            var createMethod = typeof(TUnit).GetMethodFromBase(nameof(Create), BindingFlags.Static | BindingFlags.Public, types);
                            return (
                                Types: types,
                                TryParseMethods: types.Select(
                                        t => t.GetMethodFromBase(nameof(TryParse), BindingFlags.Static | BindingFlags.Public, typeof(string), typeof(IFormatProvider), t.MakeByRefType()))
                                    .ToArray(),
                                CreateMethod: createMethod
                            );
                        })
                    .ToArray());
        }

        protected Unit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed)
        {
            Abbreviation = abbreviation;
            Name = name;
            IsMetricPrefixAllowed = isPrefixAllowed;
            FactorToBase = factorToBase;
        }

        protected Unit(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI)
        {
            Abbreviation = abbreviation;
            Name = name;
            IsMetricPrefixAllowed = false;

            Conversions.Add((abbreviation, TUnit.SIBaseUnit.Abbreviation), conversionToSI);
            Conversions.Add((TUnit.SIBaseUnit.Abbreviation, abbreviation), conversionFromSI);
        }

        /// <inheritdoc />
        public static TUnit[] Units => BaseUnits.Value;

        internal bool IsMetricPrefixAllowed { get; }
        internal double FactorToBase { get; }

        /// <inheritdoc />
        static ICompositeUnit<None, TUnit> ICompositeUnit<None, TUnit>.Create(None unit1, TUnit unit2)
        {
            return unit2;
        }

        /// <inheritdoc />
        public string ToString(string format, IFormatProvider formatProvider)
        {
            char type = format?.Length > 0 ? format[0] : 'u';

            if (type is 'u')
            {
                return Abbreviation;
            }

            return Name;
        }

        /// <summary>
        ///     Parses a string into a unit.
        /// </summary>
        /// <param name="s"></param>
        /// <param name="provider"></param>
        /// <returns></returns>
        public static TUnit Parse(string s, IFormatProvider provider = null)
        {
            return ParseInternal(s, provider);
        }

        /// <summary>
        ///     Tries to parse a string into a unit.
        /// </summary>
        /// <param name="s"></param>
        /// <param name="provider"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        public static bool TryParse([NotNullWhen(true)] string s, IFormatProvider provider, [MaybeNullWhen(false)] out TUnit result)
        {
            bool success = TryParseInternal(s, provider, out var r);
            if (success)
            {
                result = r;
                return true;
            }

            result = null;
            return false;
        }

        /// <summary>
        ///     The abbreviation or symbol of the unit.
        /// </summary>
        public string Abbreviation { get; }

        /// <summary>
        ///     The name of the unit.
        /// </summary>
        public string Name { get; }

        /// <summary>
        ///     Returns an alias of this unit.
        /// </summary>
        /// <param name="abbreviation"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        public TUnit GetAlias(string abbreviation, string name = null)
        {
            if (Conversions.TryGetValue((TUnit.SIBaseUnit.Abbreviation, Abbreviation), out Func<double, double> conversionFromSI) &&
                Conversions.TryGetValue((Abbreviation, TUnit.SIBaseUnit.Abbreviation), out Func<double, double> conversionToSI))
            {
                return Create(abbreviation, name ?? Name, conversionToSI, conversionFromSI);
            }

            return Create(abbreviation, name ?? Name, FactorToBase, IsMetricPrefixAllowed);
        }

        /// <summary>
        ///     Returns a prefixed unit of this unit.
        /// </summary>
        /// <param name="prefix"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        public TUnit GetPrefixedUnit(MetricUnitPrefix prefix)
        {
            if (prefix == MetricUnitPrefix.None)
            {
                return (TUnit)this;
            }

            if (!IsMetricPrefixAllowed)
            {
                throw new InvalidOperationException($"Unit {Name} ({Abbreviation}) does not allow metric prefixes");
            }

            var abbreviation = $"{prefix.SymbolPrefix}{Abbreviation}";
            var existingUnit = BaseUnits.Value.SingleOrDefault(u => u.Abbreviation == abbreviation);

            if (existingUnit != null)
            {
                return existingUnit;
            }

            if (FactorToBase == 0)
            {
                throw new InvalidOperationException($"Unit {Name} ({Abbreviation}) does not have a defined factor to base unit");
            }

            return Create(abbreviation, $"{prefix.NamePrefix}{Name}", FactorToBase * prefix.Factor, false);
        }

        /// <summary>
        ///     Tries to get a prefixed unit of this unit.
        /// </summary>
        /// <param name="prefix"></param>
        /// <param name="prefixedUnit"></param>
        /// <returns></returns>
        public bool TryGetPrefixedUnit(MetricUnitPrefix prefix, [NotNullWhen(true)] out TUnit prefixedUnit)
        {
            if (!IsMetricPrefixAllowed)
            {
                prefixedUnit = null;
                return false;
            }

            prefixedUnit = GetPrefixedUnit(prefix);
            return true;
        }

        /// <summary>
        ///     Returns true if this unit is equal to the base unit for the quantity.
        /// </summary>
        /// <returns></returns>
        public bool IsBaseUnit()
        {
            return FactorToBase == 1;
        }

        /// <summary>
        ///     Returns true if this unit is the base unit for the quantity and is also the base unit for the SI system.
        /// </summary>
        /// <returns></returns>
        public bool IsSIBaseUnit()
        {
            return TUnit.SIBaseUnit.Equals(this);
        }

        /// <summary>
        ///     Returns true if this unit is of an SI base quantity and is also the base unit for the quantity.
        /// </summary>
        /// <returns></returns>
        public bool IsSIUnit()
        {
            return TQuantity.Dimensions.IsSI() && IsBaseUnit();
        }

        /// <summary>
        ///     Converts the value to the specified unit.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="to"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        public double Convert(double value, TUnit to)
        {
            if (Conversions.TryGetValue((Abbreviation, to.Abbreviation), out Func<double, double> conversion))
            {
                return conversion(value);
            }

            if (Conversions.TryGetValue((Abbreviation, TUnit.SIBaseUnit.Abbreviation), out Func<double, double> convertToBase))
            {
                double inBaseUnit = convertToBase(value);

                if (Conversions.TryGetValue((TUnit.SIBaseUnit.Abbreviation, to.Abbreviation), out Func<double, double> convertFromBase))
                {
                    return convertFromBase(inBaseUnit);
                }

                if (to.FactorToBase == 0)
                {
                    throw new InvalidOperationException($"There is no known conversion from {this} to {to}");
                }

                return inBaseUnit / to.FactorToBase;
            }

            if (FactorToBase == 0)
            {
                throw new InvalidOperationException($"There is no known conversion from {this} to {to}");
            }

            if (Conversions.TryGetValue((TUnit.SIBaseUnit.Abbreviation, to.Abbreviation), out Func<double, double> convertTo))
            {
                return convertTo(value * FactorToBase);
            }

            if (to.FactorToBase == 0)
            {
                throw new InvalidOperationException($"There is no known conversion from {this} to {to}");
            }

            return value * (FactorToBase / to.FactorToBase);
        }

        /// <summary>
        ///     Implicitly converts a unit to its abbreviation.
        /// </summary>
        /// <param name="unit"></param>
        public static implicit operator string(Unit<TUnit, TQuantity> unit)
        {
            return unit.Abbreviation;
        }

        public sealed override string ToString()
        {
            return ToString("u", CultureInfo.CurrentCulture);
        }

        /// <summary>
        ///     Explicitly converts a string to a unit using invariant culture.
        /// </summary>
        /// <param name="unit"></param>
        public static explicit operator Unit<TUnit, TQuantity>(string unit)
        {
            return Parse(unit, CultureInfo.InvariantCulture);
        }

        /// <summary>
        ///     Registers an explicit conversion from one unit to another.
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <param name="conversion"></param>
        public static void RegisterExplicitConversion(TUnit from, TUnit to, Func<double, double> conversion)
        {
            Conversions.Add((from.Abbreviation, to.Abbreviation), conversion);
        }

        protected abstract TUnit Create(string abbreviation, string name, double factor, bool isPrefixAllowed);
        protected abstract TUnit Create(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI);

        private static bool IsCompositeUnitType(Type i)
        {
            if (!i.IsGenericType)
            {
                return false;
            }

            if (i.GetGenericArguments()
                .Any(t => t == typeof(TUnit) || (t.IsGenericType && t.GetGenericTypeDefinition() == IntermediateType)))
            {
                return false;
            }

            var genericTypeDefinition = i.GetGenericTypeDefinition();
            return CompositeTypes.Contains(genericTypeDefinition);
        }

        private static bool TryParseInternal([NotNullWhen(true)] string s, IFormatProvider formatProvider, [MaybeNullWhen(false)] out TUnit unit)
        {
            var frmt = formatProvider as CultureInfo ?? CultureInfo.CurrentCulture;
            s = s?.Trim();

            unit = BaseUnits.Value.FirstOrDefault(u => frmt.CompareInfo.Compare(u.Abbreviation, s) == 0 || frmt.CompareInfo.Compare(u.Name, s) == 0);

            if (unit != null)
            {
                return true;
            }

            return TryGetComponents(s, out _, out unit);
        }

        protected IUnit[] GetComponents()
        {
            if (TryGetComponents(Abbreviation, out var components, out _))
            {
                return components;
            }

            return [this];
        }

        protected virtual bool TryGetComponents<TUnit1, TUnit2>([NotNullWhen(true)] out TUnit1? unit1, [NotNullWhen(true)] out TUnit2? unit2)
            where TUnit1 : class, IUnit
            where TUnit2 : class, IUnit
        {
            if (typeof(TUnit1) == typeof(None) && TryGetComponents(Abbreviation, out var components, out var unit) && components.Length == 1)
            {
                unit1 = None.Unit as TUnit1;
                unit2 = components[0] as TUnit2;
                return unit1 is not null
                    && unit2 is not null;
            }

            if (TryGetComponents(Abbreviation, out components, out unit) && components.Length == 2)
            {
                unit1 = components[0] as TUnit1;
                unit2 = components[1] as TUnit2;
                return unit1 is not null
                    && unit2 is not null;
            }

            unit1 = null;
            unit2 = null;
            return false;
        }

        protected virtual bool TryGetComponents<TUnit1, TUnit2, TUnit3>([NotNullWhen(true)] out TUnit1? unit1, [NotNullWhen(true)] out TUnit2? unit2, [NotNullWhen(true)] out TUnit3? unit3)
            where TUnit1 : class, IUnit
            where TUnit2 : class, IUnit
            where TUnit3 : class, IUnit
        {
            if (TryGetComponents(Abbreviation, out var components, out var unit) && components.Length == 3)
            {
                unit1 = components[0] as TUnit1;
                unit2 = components[1] as TUnit2;
                unit3 = components[2] as TUnit3;
                return unit1 is not null
                    && unit2 is not null
                    && unit3 is not null;
            }

            unit1 = null;
            unit2 = null;
            unit3 = null;
            return false;
        }

        protected static bool TryGetComponents(string abbreviation, [NotNullWhen(true)] out IUnit[]? components, [NotNullWhen(true)] out TUnit? unit)
        {
            if (UnitComponents.TryGetValue(abbreviation, out var cache))
            {
                unit = cache.Unit;
                components = cache.Components;
                return true;
            }

            StringBuilder unitBuilder = new();
            var matches = Regexes.UnitCompositionRegex.Matches(abbreviation);

            Dictionary<(Type[] Types, MethodInfo[] TryParseMethods, MethodInfo CreateMethod), Dictionary<int, IUnit>> validCompositions =
                Compositions.Value.Where(c => c.Types.Count(t => t != typeof(None)) <= matches.Count)
                    .ToDictionary(
                        k => k,
                        v =>
                        {
                            if (v.Types[0] == typeof(None))
                            {
                                return new Dictionary<int, IUnit> { { 0, None.SIBaseUnit } };
                            }

                            return new Dictionary<int, IUnit>();
                        });

            if (validCompositions.Count == 0)
            {
                unit = null;
                components = null;
                return false;
            }

            var matchIndex = 0;

            foreach (Match match in matches)
            {
                var operatorGroup = match.Groups["OPERATOR"];
                var unitGroup = match.Groups["UNIT"];
                var powerGroup = match.Groups["POWER"];

                foreach (KeyValuePair<(Type[] Types, MethodInfo[] TryParseMethods, MethodInfo CreateMethod), Dictionary<int, IUnit>> composition in validCompositions.ToArray())
                {
                    // If the composition is already 'full' but we haven't processed all matches yet, then it is not valid
                    if (composition.Value.Count == composition.Key.TryParseMethods.Length)
                    {
                        validCompositions.Remove(composition.Key);
                        continue;
                    }

                    // For units that contain '.' or '/' in their abbreviation, e.g. ft.lbf (foot-pound)
                    // Try to match a combination of previous matches and the current one
                    var isFirst = true;
                    var intermediateUnit = new StringBuilder();
                    for (int i = composition.Value.Keys.MaxOrDefault(); i < matchIndex; i++)
                    {
                        if (isFirst)
                        {
                            intermediateUnit
                                .Append(matches[i].Groups["UNIT"].Value)
                                .Append(matches[i].Groups["POWER"].Value);
                            isFirst = false;
                        }
                        else
                        {
                            intermediateUnit.Append(matches[i]);
                        }
                    }

                    if (!isFirst)
                    {
                        intermediateUnit.Append(operatorGroup.Value);
                    }

                    intermediateUnit.Append(unitGroup.Value);

                    // Call the try parse method for the current composition
                    var tryParseMethod = composition.Key.TryParseMethods[composition.Value.Count];
                    object[] parameters = [intermediateUnit.ToString(), CultureInfo.InvariantCulture, null];
                    if (!(bool)tryParseMethod.Invoke(null, parameters)!)
                    {
                        if (composition.Key.TryParseMethods.Length - composition.Value.Count > matches.Count - matchIndex - 1)
                        {
                            validCompositions.Remove(composition.Key);
                        }
                    }
                    else
                    {
                        composition.Value.Add(matchIndex + 1, (IUnit)parameters[2]);
                    }
                }

                if (validCompositions.Count == 0)
                {
                    unit = null;
                    components = null;
                    return false;
                }

                var power = 1;
                if (powerGroup.Success)
                {
                    string powerString = powerGroup.Value.TrimStart('^').ReplaceSuperscriptNumbers();
                    if (!int.TryParse(powerString, out power))
                    {
                        unit = null;
                        components = null;
                        return false;
                    }
                }

                if (operatorGroup.Success)
                {
                    if (operatorGroup.Value == "/")
                    {
                        power *= -1;
                    }

                    unitBuilder.Append('.');
                }

                unitBuilder.Append(unitGroup.Value);

                if (power != 1)
                {
                    unitBuilder.Append(power.ConvertToSuperscript());
                }

                matchIndex++;
            }

            if (validCompositions.Count != 1)
            {
                unit = null;
                components = null;
                return false;
            }

            var result = validCompositions.Single();
            var createMethod = result.Key.CreateMethod;
            components = result.Value.Values.ToArray();
            unit = (TUnit)createMethod.Invoke(null, components)!;

            if (unit.Abbreviation != unitBuilder.ToString())
            {
                return false;
            }

            UnitComponents[abbreviation] = (unit, components);
            return true;

        }

        private static IEnumerable<TUnit> GetPrefixedUnits(TUnit quantityUnit)
        {
            yield return quantityUnit;
            if (!quantityUnit.IsMetricPrefixAllowed)
            {
                yield break;
            }

            foreach (var prefix in MetricUnitPrefix.Prefixes)
            {
                yield return quantityUnit.Create($"{prefix.SymbolPrefix}{quantityUnit.Abbreviation}", $"{prefix.NamePrefix}{quantityUnit.Name}", quantityUnit.FactorToBase * prefix.Factor, false);
            }
        }

        private static Lazy<TUnit[]> GenerateUnits()
        {
            return new Lazy<TUnit[]>(
                () =>
                {
                    var type = typeof(TUnit);

                    TUnit[] baseUnits = type
                        .GetProperties(BindingFlags.Static | BindingFlags.Public)
                        .Where(p => p.PropertyType == type && p.Name != nameof(IUnitMetadata<TUnit>.SIBaseUnit))
                        .SelectMany(
                            p =>
                            {
                                var u = (TUnit)p.GetValue(null)!;
                                return p.GetCustomAttributes<UnitAliasAttribute>().Select(a => u.GetAlias(a.Abbreviation, a.Name)).Prepend(u);
                            })
                        .ToArray();

                    IEnumerable<TUnit> prefixedUnits =
                        baseUnits
                            .SelectMany(GetPrefixedUnits);

                    return baseUnits.Concat(prefixedUnits.Where(u => baseUnits.All(b => u.Abbreviation != b.Abbreviation))).ToArray();
                });
        }

        private static TUnit ParseInternal(string s, IFormatProvider formatProvider)
        {
            if (!TryParseInternal(s, formatProvider, out var unit))
            {
                throw new ArgumentException($"Unit {s} is not recognized as a valid unit for {typeof(TQuantity)}");
            }

            return unit;
        }

        bool ICompositeUnit<None, TUnit>.TryGetComponents([NotNullWhen(true)] out None? unit1, [NotNullWhen(true)] out TUnit? unit2)
        {
            unit1 = None.Unit;
            unit2 = (TUnit)this;
            return true;
        }
    }
}