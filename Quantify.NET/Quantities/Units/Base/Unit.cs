using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using Quantify.NET.Attributes;
using Quantify.NET.Contracts;
using Quantify.NET.Extensions;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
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
        private static readonly (MethodInfo[] TryParseMethods, MethodInfo CreateMethod)[] Compositions;

        // ReSharper disable once StaticMemberInGenericType
        private static readonly Dictionary<(string, string), Func<double, double>> Conversions = new();

        static Unit()
        {
            BaseUnits = GenerateUnits();

            Compositions = typeof(TUnit).GetInterfaces()
                .Where(IsCompositeUnitType)
                .Select(
                    i =>
                    {
                        Type[] types = i.GetGenericArguments();
                        var createMethod = typeof(TUnit).GetMethodFromBase(nameof(Create), BindingFlags.Static | BindingFlags.Public, types);
                        return (
                            TryParseMethods: types.Select(
                                    t => t.GetMethodFromBase(nameof(TryParse), BindingFlags.Static | BindingFlags.Public, typeof(string), typeof(IFormatProvider), t.MakeByRefType()))
                                .ToArray(),
                            CreateMethod: createMethod
                        );
                    })
                .ToArray();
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

        internal bool IsMetricPrefixAllowed { get; }
        internal double FactorToBase { get; }
        public string Abbreviation { get; }
        public string Name { get; }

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

        public static TUnit Parse(string s, IFormatProvider provider)
        {
            return ParseInternal(s, provider);
        }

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

        public TUnit GetAlias(string abbreviation, string name = null)
        {
            if (Conversions.TryGetValue((TUnit.SIBaseUnit.Abbreviation, Abbreviation), out Func<double, double> conversionFromSI) &&
                Conversions.TryGetValue((Abbreviation, TUnit.SIBaseUnit.Abbreviation), out Func<double, double> conversionToSI))
            {
                return Create(abbreviation, name ?? Name, conversionToSI, conversionFromSI);
            }

            return Create(abbreviation, name ?? Name, FactorToBase, IsMetricPrefixAllowed);
        }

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

            if (FactorToBase == 0)
            {
                throw new InvalidOperationException($"Unit {Name} ({Abbreviation}) does not have a defined factor to base unit");
            }

            return Create($"{prefix.SymbolPrefix}{Abbreviation}", $"{prefix.NamePrefix}{Name}", FactorToBase * prefix.Factor, false);
        }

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

        public bool IsBaseUnit()
        {
            return TUnit.SIBaseUnit.Equals(this);
        }

        public bool IsSIUnit()
        {
            return TQuantity.Dimensions.IsSI() && IsBaseUnit();
        }

        public double Convert(double value, TUnit to)
        {
            if (Conversions.TryGetValue((Abbreviation, to.Abbreviation), out Func<double, double> conversion))
            {
                return conversion(value);
            }

            if (Conversions.TryGetValue((Abbreviation, TUnit.SIBaseUnit.Abbreviation), out Func<double, double> convertToBase) &&
                Conversions.TryGetValue((TUnit.SIBaseUnit.Abbreviation, to.Abbreviation), out Func<double, double> convertFromBase))
            {
                return convertFromBase(convertToBase(value));
            }

            if (FactorToBase == 0 || to.FactorToBase == 0)
            {
                throw new InvalidOperationException($"There is no known conversion from {this} to {to}");
            }

            return value * (FactorToBase / to.FactorToBase);
        }


        public static implicit operator string(Unit<TUnit, TQuantity> unit)
        {
            return unit.Abbreviation;
        }

        public sealed override string ToString()
        {
            return ToString("u", CultureInfo.CurrentCulture);
        }

        public static explicit operator Unit<TUnit, TQuantity>(string unit)
        {
            return Parse(unit, CultureInfo.CurrentCulture);
        }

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
                .Any(t => t == NoneType || (t.IsGenericType && t.GetGenericTypeDefinition() == IntermediateType)))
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

            StringBuilder unitBuilder = new();
            var matches = Regex.Matches(s, @"(?<OPERATOR>[\.\/])?(?<UNIT>[\w°]+)(?<POWER>(?:(?:\^-?\d+?)|(?:⁻?[⁰¹²³⁴⁵⁶⁷⁸⁹]+)))?");

            Dictionary<(MethodInfo[] TryParseMethods, MethodInfo CreateMethod), List<object>> validCompositions =
                Compositions.Where(c => c.TryParseMethods.Length == matches.Count).ToDictionary(k => k, v => new List<object>());
            if (validCompositions.Count == 0)
            {
                return false;
            }

            var compositionIndex = 0;
            foreach (Match match in matches)
            {
                var operatorGroup = match.Groups["OPERATOR"];
                var unitGroup = match.Groups["UNIT"];
                var powerGroup = match.Groups["POWER"];

                foreach (KeyValuePair<(MethodInfo[] TryParseMethods, MethodInfo CreateMethod), List<object>> composition in validCompositions.ToArray())
                {
                    var tryParseMethod = composition.Key.TryParseMethods[compositionIndex];

                    object[] parameters = [unitGroup.Value, formatProvider, null];
                    if (!(bool)tryParseMethod.Invoke(null, parameters)!)
                    {
                        validCompositions.Remove(composition.Key);
                    }

                    composition.Value.Add(parameters[2]);
                }

                if (validCompositions.Count == 0)
                {
                    return false;
                }

                var power = 1;
                if (powerGroup.Success)
                {
                    string powerString = powerGroup.Value.TrimStart('^').ReplaceSuperscriptNumbers();
                    if (!int.TryParse(powerString, out power))
                    {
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

                compositionIndex++;
            }

            if (validCompositions.Count != 1)
            {
                return false;
            }

            KeyValuePair<(MethodInfo[] TryParseMethods, MethodInfo CreateMethod), List<object>> resultingComposition = validCompositions.Single();

            var createMethod = resultingComposition.Key.CreateMethod;

            unit = (TUnit)createMethod.Invoke(null, resultingComposition.Value.ToArray());

            return unit?.Abbreviation == unitBuilder.ToString();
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
                yield return quantityUnit.GetPrefixedUnit(prefix);
            }
        }

        private static Lazy<TUnit[]> GenerateUnits()
        {
            return new Lazy<TUnit[]>(
                () =>
                {
                    var type = typeof(TUnit);

                    return type
                        .GetProperties(BindingFlags.Static | BindingFlags.Public)
                        .Where(p => p.PropertyType == type && p.Name != nameof(IUnitMetadata<TUnit>.SIBaseUnit))
                        .SelectMany(
                            p =>
                            {
                                var u = (TUnit)p.GetValue(null)!;
                                return p.GetCustomAttributes<UnitAliasAttribute>().Select(a => u.GetAlias(a.Abbreviation, a.Name)).Prepend(u);
                            })
                        .SelectMany(GetPrefixedUnits)
                        .ToArray();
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
    }
}