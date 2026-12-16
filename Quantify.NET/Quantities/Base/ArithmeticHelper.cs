using Quantify.NET.Numerics;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using System;
using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;

namespace Quantify.NET.Quantities.Base
{
    internal static class ArithmeticHelper
    {
        private static class SimplifiedUnitCache<TUnit>
            where TUnit : Unit<TUnit>, IUnitMetadata<TUnit>, ICompositeUnit<None, TUnit>
        {
            // Keyed by abbreviation; the source unit is kept because different compositions can share an abbreviation
            // with a different conversion, e.g. hp·h is both horsepower hour and hectopond hand
            public static readonly ConcurrentDictionary<string, (TUnit Source, TUnit Simplified)> Cache = new();
        }

        internal static void ClearSimplificationCache<TUnit>()
            where TUnit : Unit<TUnit>, IUnitMetadata<TUnit>, ICompositeUnit<None, TUnit>
        {
            SimplifiedUnitCache<TUnit>.Cache.Clear();
        }

        /// <summary>
        /// Determines whether two units convert to the base unit identically, tolerating rounding of the rational factors.
        /// </summary>
        internal static bool HasSameConversion<TUnit>(TUnit unit, TUnit other)
            where TUnit : IUnit<TUnit>, IUnitMetadata<TUnit>
        {
            return ReferenceEquals(unit, other)
                || (IsSameValue(unit.FactorToBase, other.FactorToBase) && IsSameValue(unit.OffsetToBase, other.OffsetToBase));
        }

        /// <summary>
        /// Determines whether two rational values are equal within a small tolerance, to account for rounding of the rational factors.
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns></returns>
        internal static bool IsSameValue(Rational128 a, Rational128 b)
        {
            if (a == b)
            {
                return true;
            }

            double x = (double)a;
            double y = (double)b;
            return Math.Abs(x - y) <= 1e-12 * Math.Max(Math.Abs(x), Math.Abs(y));
        }

        /// <summary>
        /// Replaces a composed unit (e.g. N·m or kJ·s⁻¹) by an equivalent named unit, with or without metric prefix (e.g. J or kW), if one exists.
        /// </summary>
        public static TUnit Simplify<TUnit>(this TUnit unit)
            where TUnit : Unit<TUnit>, IUnitMetadata<TUnit>, ICompositeUnit<None, TUnit>
        {
            if (string.IsNullOrEmpty(unit.Abbreviation))
            {
                return unit;
            }

            var cache = SimplifiedUnitCache<TUnit>.Cache;
            if (cache.TryGetValue(unit.Abbreviation, out var cached) && HasSameConversion(cached.Source, unit))
            {
                return cached.Simplified;
            }

            if (!IsComposed(unit.Abbreviation))
            {
                cache.TryAdd(unit.Abbreviation, (unit, unit));
                return unit;
            }

            if (unit.Abbreviation == TUnit.BaseUnit.Abbreviation)
            {
                cache.TryAdd(unit.Abbreviation, (unit, TUnit.BaseUnit));
                return TUnit.BaseUnit;
            }

            double factor = unit.Convert(1d, TUnit.SIBaseUnit);
            TUnit? preferred = TryGetPrefixed(TUnit.BaseUnit, factor) ?? TryGetPrefixed(TUnit.SIBaseUnit, factor);
            if (preferred is not null)
            {
                cache.TryAdd(unit.Abbreviation, (unit, preferred));
                return preferred;
            }

            TUnit? prefixedMatch = null;
            foreach (TUnit candidate in TUnit.RegisteredUnits)
            {
                if (IsComposed(candidate.Abbreviation) || candidate.Convert(0d, TUnit.SIBaseUnit) != 0d)
                {
                    continue;
                }

                if (IsSameFactor(candidate.Convert(1d, TUnit.SIBaseUnit), factor))
                {
                    cache.TryAdd(unit.Abbreviation, (unit, candidate));
                    return candidate;
                }

                if (prefixedMatch is null)
                {
                    foreach (MetricUnitPrefix prefix in MetricUnitPrefix.Prefixes)
                    {
                        if (candidate.TryGetPrefixedUnit(prefix, out TUnit? prefixed) && IsSameFactor(prefixed.Convert(1d, TUnit.SIBaseUnit), factor))
                        {
                            prefixedMatch = prefixed;
                            break;
                        }
                    }
                }
            }

            var simplified = prefixedMatch ?? unit;
            cache.TryAdd(unit.Abbreviation, (unit, simplified));
            return simplified;
        }

        private static TUnit? TryGetPrefixed<TUnit>(TUnit unit, double factor)
            where TUnit : Unit<TUnit>, IUnitMetadata<TUnit>, ICompositeUnit<None, TUnit>
        {
            if (IsComposed(unit.Abbreviation))
            {
                return null;
            }

            if (IsSameFactor(unit.Convert(1d, TUnit.SIBaseUnit), factor))
            {
                return unit;
            }

            foreach (MetricUnitPrefix prefix in MetricUnitPrefix.Prefixes)
            {
                if (unit.TryGetPrefixedUnit(prefix, out TUnit? prefixed) && IsSameFactor(prefixed.Convert(1d, TUnit.SIBaseUnit), factor))
                {
                    return prefixed;
                }
            }

            return null;
        }

        private static bool IsComposed(string abbreviation) => abbreviation.IndexOf('·') >= 0 || abbreviation.IndexOf('⁻') >= 0;

        /// <summary>
        /// Gets the energy unit for the product of a power and a time unit, e.g. kW × h = kWh, W × s = J or hp × h = hp·h.
        /// Returns false for composed (e.g. J/s) or non-linear (e.g. dBm) units, which can not be combined into a single energy unit.
        /// </summary>
        public static bool TryGetEnergyUnit(PowerUnit power, TimeUnit time, [NotNullWhen(true)] out EnergyUnit? energy)
        {
            if (IsComposedOrNonLinear(power) || IsComposedOrNonLinear(time))
            {
                energy = null;
                return false;
            }

            energy = EnergyUnit.CreateFrom(power, time).Simplify();
            return true;
        }

        private static bool IsComposedOrNonLinear<TUnit>(TUnit unit)
            where TUnit : Unit<TUnit>, IUnitMetadata<TUnit>, ICompositeUnit<None, TUnit>
        {
            return IsComposed(unit.Abbreviation) || unit.Abbreviation.IndexOf('/') >= 0 || !unit.IsLinearConversion(TUnit.BaseUnit);
        }

        private static bool IsSameFactor(double a, double b) => Math.Abs(a - b) <= 1e-12 * Math.Abs(b);

        /// <summary>
        /// Converts the given value in the given unit to the SI base unit.
        /// </summary>
        public static double ToSI<TUnit>(this TUnit unit, double value)
            where TUnit : Unit<TUnit>, IUnitMetadata<TUnit>, ICompositeUnit<None, TUnit>
        {
            return unit.Convert(value, TUnit.SIBaseUnit);
        }

        /// <summary>
        /// Converts the given value in the given unit to the SI base unit.
        /// </summary>
        public static TValue ToSI<TValue, TUnit>(this TUnit unit, TValue value)
            where TUnit : Unit<TUnit>, IUnitMetadata<TUnit>, ICompositeUnit<None, TUnit>
            where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
        {
            return unit.Convert(value, TUnit.SIBaseUnit);
        }

        /// <summary>
        /// Aligns a kinematic quantity (composed of length and time) with a time quantity, so both use the same time unit.
        /// Falls back to SI base units when the kinematic unit can not be decomposed.
        /// </summary>
        public static (double Value, double Time, LengthUnit LengthUnit, TimeUnit TimeUnit) AlignKinematic<TUnit>(double value, TUnit unit, Time time)
            where TUnit : Unit<TUnit>, IUnitMetadata<TUnit>, ICompositeUnit<None, TUnit>, ICompositeUnit<LengthUnit, TimeUnit>
        {
            if (unit.TryGetComponents(out LengthUnit? lengthUnit, out TimeUnit? timeUnit))
            {
                return (value, time.ConvertTo(timeUnit).Value, lengthUnit, timeUnit);
            }

            return (unit.ToSI(value), time.ConvertTo(TimeUnit.SIBaseUnit).Value, LengthUnit.SIBaseUnit, TimeUnit.SIBaseUnit);
        }

        /// <summary>
        /// Aligns a kinematic quantity (composed of length and time) with a time quantity, so both use the same time unit.
        /// Falls back to SI base units when the kinematic unit can not be decomposed.
        /// </summary>
        public static (TValue Value, TValue Time, LengthUnit LengthUnit, TimeUnit TimeUnit) AlignKinematic<TValue, TUnit>(TValue value, TUnit unit, Time<TValue> time)
            where TUnit : Unit<TUnit>, IUnitMetadata<TUnit>, ICompositeUnit<None, TUnit>, ICompositeUnit<LengthUnit, TimeUnit>
            where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
        {
            if (unit.TryGetComponents(out LengthUnit? lengthUnit, out TimeUnit? timeUnit))
            {
                return (value, time.ConvertTo(timeUnit).Value, lengthUnit, timeUnit);
            }

            return (unit.ToSI(value), time.ConvertTo(TimeUnit.SIBaseUnit).Value, LengthUnit.SIBaseUnit, TimeUnit.SIBaseUnit);
        }


        /// <summary>
        /// Aligns two kinematic quantities (composed of length and time), so both use the same length and time unit.
        /// Falls back to SI base units when the units can not be decomposed.
        /// </summary>
        public static (double Left, double Right, TimeUnit TimeUnit) AlignKinematic<TLeftUnit, TRightUnit>(double left, TLeftUnit leftUnit, double right, TRightUnit rightUnit)
            where TLeftUnit : Unit<TLeftUnit>, IUnitMetadata<TLeftUnit>, ICompositeUnit<None, TLeftUnit>, ICompositeUnit<LengthUnit, TimeUnit>
            where TRightUnit : Unit<TRightUnit>, IUnitMetadata<TRightUnit>, ICompositeUnit<None, TRightUnit>, ICompositeUnit<LengthUnit, TimeUnit>
        {
            if (leftUnit.TryGetComponents(out LengthUnit? l1, out TimeUnit? t1) &&
                rightUnit.TryGetComponents(out LengthUnit? l2, out TimeUnit? t2) &&
                l1 == l2 && t1 == t2)
            {
                return (left, right, t1);
            }

            return (leftUnit.ToSI(left), rightUnit.ToSI(right), TimeUnit.SIBaseUnit);
        }

        /// <summary>
        /// Aligns two kinematic quantities (composed of length and time), so both use the same length and time unit.
        /// Falls back to SI base units when the units can not be decomposed.
        /// </summary>
        public static (TValue Left, TValue Right, TimeUnit TimeUnit) AlignKinematic<TValue, TLeftUnit, TRightUnit>(TValue left, TLeftUnit leftUnit, TValue right, TRightUnit rightUnit)
            where TLeftUnit : Unit<TLeftUnit>, IUnitMetadata<TLeftUnit>, ICompositeUnit<None, TLeftUnit>, ICompositeUnit<LengthUnit, TimeUnit>
            where TRightUnit : Unit<TRightUnit>, IUnitMetadata<TRightUnit>, ICompositeUnit<None, TRightUnit>, ICompositeUnit<LengthUnit, TimeUnit>
            where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
        {
            if (leftUnit.TryGetComponents(out LengthUnit? l1, out TimeUnit? t1) &&
                rightUnit.TryGetComponents(out LengthUnit? l2, out TimeUnit? t2) &&
                l1 == l2 && t1 == t2)
            {
                return (left, right, t1);
            }

            return (leftUnit.ToSI(left), rightUnit.ToSI(right), TimeUnit.SIBaseUnit);
        }
    }
}
