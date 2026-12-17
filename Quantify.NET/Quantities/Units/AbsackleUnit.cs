using System;
using Quantify.NET.Globalization;
using Quantify.NET.Numerics;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using CompositeAbsackleUnitBuilder = Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
    Quantify.NET.Quantities.Units.LengthUnit, Quantify.NET.Quantities.Units.Base.Composition.SixthPowerUnitBuilder<
        Quantify.NET.Quantities.Units.LengthUnit,
        Quantify.NET.Quantities.Units.TimeUnit,
        Quantify.NET.Quantities.Units.AbsackleUnit>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Absackle is the sixth time-integral of displacement
    /// </summary>
    public sealed partial record AbsackleUnit : 
        KinematicUnit<AbsackleUnit, CompositeAbsackleUnitBuilder>, IUnitMetadata<AbsackleUnit>, ICompositeUnit<LengthUnit, TimeUnit>
    {
        bool IUnitMetadata<AbsackleUnit>.OmitValueSeparator { get; init; } = false;

        private AbsackleUnit(string abbreviation, string name, Rational128 factorToBase) : base(abbreviation, name, factorToBase)
        {
        }

        private AbsackleUnit(string abbreviation, string name, Func<Rational128, Rational128> conversionToSI, Func<Rational128, Rational128> conversionFromSI) : base(abbreviation, name, conversionToSI, conversionFromSI)
        {
        }

        /// <inheritdoc/>
        public static Dimensions Dimensions { get; } = new(length: 1, time: 6);

        /// <inheritdoc/>
        public static AbsackleUnit SIBaseUnit { get; } = Meter.Second.ToTheSixthPower;

        /// <inheritdoc/>
        public static AbsackleUnit BaseUnit { get; } = SIBaseUnit;

        /// <summary>
        /// Create a new AbsackleUnit from a LengthUnit and a TimeUnit
        /// </summary>
        /// <param name="length"></param>
        /// <param name="time"></param>
        /// <returns></returns>
        public static AbsackleUnit CreateFrom(LengthUnit length, TimeUnit time)
        {
            return GetOrAddComposite(length, time, static (lengthUnit, timeUnit) =>
            {
                var abbreviation = $"{lengthUnit.Abbreviation}·{timeUnit.Abbreviation}⁶";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(lengthUnit).And(timeUnit, 6).Build(unitName => new AbsackleUnit(
                        abr,
                        unitName,
                        lengthUnit.FactorToBase * (timeUnit.FactorToBase * timeUnit.FactorToBase * timeUnit.FactorToBase * timeUnit.FactorToBase * timeUnit.FactorToBase * timeUnit.FactorToBase)
                        )));
            });
        }

        /// <inheritdoc/>
        static ICompositeUnit<LengthUnit, TimeUnit> ICompositeUnit<LengthUnit, TimeUnit>.CreateFrom(LengthUnit unit1, TimeUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc/>
        static AbsackleUnit[] IUnitMetadata<AbsackleUnit>.GetDeclaredUnits()
        {
            return [];
        }

        /// <inheritdoc/>
        protected override AbsackleUnit Create(string abbreviation, string name, Rational128 factor, Rational128 offset, bool isPrefixAllowed)
        {
            return new(abbreviation, name, factor);
        }

        /// <inheritdoc/>
        protected override AbsackleUnit Create(string abbreviation, string name, Func<Rational128, Rational128> conversionToSI, Func<Rational128, Rational128> conversionFromSI)
        {
            return new(abbreviation, name, conversionToSI, conversionFromSI);
        }
    }
}
