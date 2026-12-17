using Quantify.NET.Globalization;
using Quantify.NET.Numerics;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using System;
using CompositeAccelerationUnitBuilder = Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
    Quantify.NET.Quantities.Units.LengthUnit, Quantify.NET.Quantities.Units.Base.Composition.SeventhPowerUnitBuilder<
        Quantify.NET.Quantities.Units.LengthUnit,
        Quantify.NET.Quantities.Units.TimeUnit,
        Quantify.NET.Quantities.Units.AbsopUnit>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Absop is the seventh time-integral of displacement
    /// </summary>
    public sealed partial record AbsopUnit : 
        KinematicUnit<AbsopUnit, CompositeAccelerationUnitBuilder>, IUnitMetadata<AbsopUnit>, ICompositeUnit<LengthUnit, TimeUnit>
    {
        bool IUnitMetadata<AbsopUnit>.OmitValueSeparator { get; init; } = false;

        private AbsopUnit(string abbreviation, string name, Rational128 factorToBase) : base(abbreviation, name, factorToBase)
        {
        }

        private AbsopUnit(string abbreviation, string name, Func<Rational128, Rational128> conversionToSI, Func<Rational128, Rational128> conversionFromSI) : base(abbreviation, name, conversionToSI, conversionFromSI)
        {
        }
        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(length: 1, time: 7);

        /// <inheritdoc />
        public static AbsopUnit SIBaseUnit { get; } = Meter.Second.ToTheSeventhPower;

        /// <inheritdoc/>
        public static AbsopUnit BaseUnit { get; } = SIBaseUnit;

        /// <inheritdoc />
        public static AbsopUnit CreateFrom(LengthUnit length, TimeUnit time)
        {
            return GetOrAddComposite(length, time, static (lengthUnit, timeUnit) =>
            {
                var abbreviation = $"{lengthUnit.Abbreviation}·{timeUnit.Abbreviation}⁷";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(lengthUnit).And(timeUnit, 7).Build(unitName => new AbsopUnit(
                        abr,
                        unitName,
                        lengthUnit.FactorToBase * (timeUnit.FactorToBase * timeUnit.FactorToBase * timeUnit.FactorToBase * timeUnit.FactorToBase * timeUnit.FactorToBase * timeUnit.FactorToBase * timeUnit.FactorToBase))));
            });
        }

        static ICompositeUnit<LengthUnit, TimeUnit> ICompositeUnit<LengthUnit, TimeUnit>.CreateFrom(LengthUnit unit1, TimeUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        static AbsopUnit[] IUnitMetadata<AbsopUnit>.GetDeclaredUnits()
        {
            return [];
        }

        /// <inheritdoc />
        protected override AbsopUnit Create(string abbreviation, string name, Rational128 factor, Rational128 offset, bool isPrefixAllowed)
        {
            return new(abbreviation, name, factor);
        }

        /// <inheritdoc />
        protected override AbsopUnit Create(string abbreviation, string name, Func<Rational128, Rational128> conversionToSI, Func<Rational128, Rational128> conversionFromSI)
        {
            return new(abbreviation, name, conversionToSI, conversionFromSI);
        }
    }
}
