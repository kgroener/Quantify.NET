using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Reflection;
using Microsoft.VisualBasic;
using Quantify.NET.Contracts;
using Quantify.NET.Quantities.Units.Base.Composition;

namespace Quantify.NET.Quantities.Units.Base
{
    public abstract record Unit<TUnit, TQuantity> : IUnit<TUnit, TQuantity>, ICompositeUnit<TUnit, None, TUnit>
        where TQuantity : IQuantity<TQuantity, TUnit>,
        IQuantityMetadata<TQuantity, TUnit>
        where TUnit : IUnit<TUnit, TQuantity>,
        IUnitMetadata<TUnit>,
        ICompositeUnit<TUnit, None, TUnit>
    {
        private static readonly Dictionary<(string, string), Func<double, double>> _conversions = new();

        protected Unit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed)
        {
            Abbreviation = abbreviation;
            Name = name;
            IsPrefixAllowed = isPrefixAllowed;
            FactorToBase = factorToBase;
        }

        protected Unit(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI)
        {
            Abbreviation = abbreviation;
            Name = name;
            IsPrefixAllowed = false;
            _conversions.Add((abbreviation, TUnit.BaseUnit.Abbreviation), conversionToSI);
            _conversions.Add((TUnit.BaseUnit.Abbreviation, abbreviation), conversionFromSI);
        }

        public bool IsSIUnit()
        {
            return TQuantity.Dimensions.IsSI && IsBaseUnit();
        }

        public bool IsBaseUnit()
        {
            return TUnit.BaseUnit.Equals(this);
        }

        internal bool IsPrefixAllowed { get; }
        internal double FactorToBase { get; }
        public string Abbreviation { get; }
        public string Name { get; }

        public TUnit GetPrefixedUnit(UnitPrefix prefix)
        {
            if (prefix == UnitPrefix.None)
            {
                return (TUnit)(IUnit<TUnit, TQuantity>)this;
            }

            if (!IsPrefixAllowed)
            {
                throw new InvalidOperationException($"Unit {Name}({Abbreviation}) does not allow prefixes");
            }

            if (FactorToBase == 0)
            {
                throw new InvalidOperationException($"Unit {Name}({Abbreviation}) does not have a defined factor to base unit");
            }

            return Create($"{prefix.SymbolPrefix}{Abbreviation}", $"{prefix.NamePrefix}{Name}", FactorToBase * prefix.Factor, false);
        }

        protected abstract TUnit Create(string abbreviation, string name, double factor, bool isPrefixAllowed);

        public bool TryGetPrefixedUnit(UnitPrefix prefix, [NotNullWhen(true)] out TUnit prefixedUnit)
        {
            if (!IsPrefixAllowed)
            {
                prefixedUnit = default;
                return false;
            }

            prefixedUnit = GetPrefixedUnit(prefix);
            return true;
        }

        public sealed override string ToString()
        {
            return ToString("u", CultureInfo.CurrentCulture);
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

        protected static TUnit[] GenerateUnits()
        {
            var type = typeof(TUnit);

            TUnit[] baseUnits = type
                .GetProperties(BindingFlags.Static | BindingFlags.Public)
                .Where(p => p.PropertyType == type && p.Name != nameof(IUnitMetadata<TUnit>.BaseUnit))
                .Select(p => (TUnit)p.GetValue(null)!)
                .SelectMany(GetPrefixedUnits)
                .ToArray();

            //var compositions = type.GetInterfaces()
            //    .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(ICompositeUnit<,,>))
            //    .Select(i => (Unit1: i.GetGenericArguments()[1], Unit2: i.GetGenericArguments()[2]))
            //    .ToArray();


            //var compositeUnits = 


            return baseUnits;
        }

        private static IEnumerable<TUnit> GetPrefixedUnits(TUnit quantityUnit)
        {
            yield return quantityUnit;
            if (!((Unit<TUnit, TQuantity>)(IUnit<TUnit, TQuantity>)quantityUnit).IsPrefixAllowed)
            {
                yield break;
            }

            foreach (var prefix in UnitPrefix.Prefixes)
            {
                yield return quantityUnit.GetPrefixedUnit(prefix);
            }
        }

        private static TUnit ParseInternal(string s, IFormatProvider formatProvider)
        {
            if (!TryParseInternal(s, formatProvider, out var unit))
            {
                throw new ArgumentException($"Unit {s} is not recognized as a valid unit for {typeof(TQuantity)}");
            }

            return unit;
        }

        private static bool TryParseInternal([NotNullWhen(true)] string s, IFormatProvider formatProvider, [MaybeNullWhen(false)] out TUnit unit)
        {
            var frmt = formatProvider as CultureInfo ?? CultureInfo.CurrentCulture;
            s = s?.Trim();

            unit = TUnit.Units.FirstOrDefault(u => frmt.CompareInfo.Compare(u.Abbreviation, s) == 0 || frmt.CompareInfo.Compare(u.Name, s) == 0);
            return unit != null;
        }

        public static void RegisterExplicitConversion(TUnit from, TUnit to, Func<double, double> conversion)
        {
            _conversions.Add((from.Abbreviation, to.Abbreviation), conversion);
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

            result = default;
            return false;
        }

        public static TUnit Create(None unit1, TUnit unit2)
        {
            return unit2;
        }

        public static implicit operator string(Unit<TUnit, TQuantity> unit)
        {
            return unit.Abbreviation;
        }

        public static explicit operator Unit<TUnit, TQuantity>(string unit)
        {
            return (Unit<TUnit, TQuantity>)(IUnit<TUnit, TQuantity>)Parse(unit, CultureInfo.CurrentCulture);
        }
    }
}
