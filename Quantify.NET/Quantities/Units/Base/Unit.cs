using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using Quantify.NET.Contracts;

namespace Quantify.NET.Quantities.Units.Base
{
    public abstract record Unit<TQuantity, TUnit> : IFormattable
        where TQuantity : IQuantity<TQuantity, TUnit>, IContainUnits<TQuantity, TUnit>, IQuantityDimensions, IParsable<TQuantity>
        where TUnit : Unit<TQuantity, TUnit>, IQuantityUnit<TUnit>, IParsable<TUnit>
    {
        protected Unit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed)
        {
            Abbreviation = abbreviation;
            Name = name;
            FactorToBase = factorToBase;
            IsPrefixAllowed = isPrefixAllowed;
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
            if (!IsPrefixAllowed)
            {
                throw new InvalidOperationException($"Unit {Name}({Abbreviation}) does not allow prefixes");
            }

            return Create($"{prefix.SymbolPrefix}{Abbreviation}", $"{prefix.NamePrefix}{Name}", FactorToBase * prefix.Factor, false);
        }

        protected abstract TUnit Create(string abbreviation, string name, double factor, bool isPrefixAllowed);

        public bool TryGetPrefixedUnit(UnitPrefix prefix, [NotNullWhen(true)] out TUnit prefixedUnit)
        {
            if (!IsPrefixAllowed)
            {
                prefixedUnit = null;
                return false;
            }

            prefixedUnit = GetPrefixedUnit(prefix);
            return true;
        }

        public static implicit operator string(Unit<TQuantity, TUnit> unit)
        {
            return unit.Abbreviation;
        }

        public static explicit operator Unit<TQuantity, TUnit>(string unit)
        {
            return TQuantity.Units.FirstOrDefault(u => u.Abbreviation == unit || u.Name == unit) ??
                   throw new ArgumentException($"Unit {unit} is not recognized as a valid unit for {typeof(TQuantity)}");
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

            return type
                .GetProperties(BindingFlags.Static | BindingFlags.Public)
                .Where(p => p.PropertyType == type && p.Name != nameof(IQuantityUnit<TUnit>.BaseUnit))
                .Select(p => (TUnit)p.GetValue(null)!)
                .SelectMany(GetPrefixedUnits)
                .ToArray();
        }

        private static IEnumerable<TUnit> GetPrefixedUnits(TUnit quantityUnit)
        {
            yield return quantityUnit;
            if (!quantityUnit.IsPrefixAllowed)
            {
                yield break;
            }

            foreach (var prefix in UnitPrefix.Prefixes)
            {
                yield return quantityUnit.GetPrefixedUnit(prefix);
            }
        }
    }
}
