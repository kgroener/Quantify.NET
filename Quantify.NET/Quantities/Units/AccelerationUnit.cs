using System;
using Quantify.NET.Globalization;
using Quantify.NET.Numerics;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using CompositeAccelerationUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.LengthUnit,
    Quantify.NET.Quantities.Units.TimeUnit, Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.LengthUnit, Quantify.NET.Quantities.Units.Base.Composition.SquaredUnitBuilder<
            Quantify.NET.Quantities.Units.LengthUnit,
            Quantify.NET.Quantities.Units.TimeUnit,
            Quantify.NET.Quantities.Units.AccelerationUnit>>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Acceleration is the rate of change of velocity with respect to time.
    /// </summary>
    public sealed partial record AccelerationUnit :
        KinematicUnit<AccelerationUnit, CompositeAccelerationUnitBuilder>,
        IUnitMetadata<AccelerationUnit>,
        ICompositeUnit<LengthUnit, TimeUnit>
    {
        private AccelerationUnit(string abbreviation, string name, Rational128 factorToBase) : base(abbreviation, name, factorToBase)
        {
        }

        private AccelerationUnit(string abbreviation, string name, Func<Rational128, Rational128> conversionToSI, Func<Rational128, Rational128> conversionFromSI) : base(
            abbreviation,
            name,
            conversionToSI,
            conversionFromSI)
        {
        }
        
        /// <inheritdoc />
        public static AccelerationUnit SIBaseUnit { get; } = Meter.Per.Second.Squared;

        /// <inheritdoc/>
        public static AccelerationUnit BaseUnit { get; } = SIBaseUnit;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(length: 1, time: -2);

        bool IUnitMetadata<AccelerationUnit>.OmitValueSeparator { get; init; } = false;

        /// <inheritdoc />
        public static AccelerationUnit CreateFrom(LengthUnit length, TimeUnit time)
        {
            return GetOrAddComposite(length, time, static (lengthUnit, timeUnit) =>
            {
                var abbreviation = $"{lengthUnit.Abbreviation}·{timeUnit.Abbreviation}⁻²";
                return GetOrAdd(abbreviation, abr => UnitName.Of(lengthUnit).Per(timeUnit, 2).Build(unitName => new AccelerationUnit(
                    abr,
                    unitName,
                    lengthUnit.FactorToBase / (timeUnit.FactorToBase * timeUnit.FactorToBase))));
            });
        }

        static ICompositeUnit<LengthUnit, TimeUnit> ICompositeUnit<LengthUnit, TimeUnit>.CreateFrom(LengthUnit unit1, TimeUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        static AccelerationUnit[] IUnitMetadata<AccelerationUnit>.GetDeclaredUnits()
        {
            return [];
        }

        /// <inheritdoc />
        protected override AccelerationUnit Create(string abbreviation, string name, Rational128 factor, Rational128 offset, bool isPrefixAllowed)
        {
            return new AccelerationUnit(abbreviation, name, factor);
        }

        /// <inheritdoc />
        protected override AccelerationUnit Create(string abbreviation, string name, Func<Rational128, Rational128> conversionToSI, Func<Rational128, Rational128> conversionFromSI)
        {
            return new AccelerationUnit(abbreviation, name, conversionToSI, conversionFromSI);
        }
    }
}
