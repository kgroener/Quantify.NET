using System;
using Quantify.NET.Globalization;
using Quantify.NET.Numerics;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using CompositeSnapUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.LengthUnit,
    Quantify.NET.Quantities.Units.TimeUnit, Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.LengthUnit, Quantify.NET.Quantities.Units.Base.Composition.FourthPowerUnitBuilder<
            Quantify.NET.Quantities.Units.LengthUnit,
            Quantify.NET.Quantities.Units.TimeUnit,
            Quantify.NET.Quantities.Units.SnapUnit>>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Snap is the fourth time derivative of position.
    /// </summary>
    public sealed partial record SnapUnit :
        KinematicUnit<SnapUnit, CompositeSnapUnitBuilder>,
        IUnitMetadata<SnapUnit>,
        ICompositeUnit<LengthUnit, TimeUnit>
    {
        bool IUnitMetadata<SnapUnit>.OmitValueSeparator { get; init; } = false;

        private SnapUnit(string abbreviation, string name, Rational128 factorToBase) : base(abbreviation, name, factorToBase)
        {
        }

        private SnapUnit(string abbreviation, string name, Func<Rational128, Rational128> conversionToSI, Func<Rational128, Rational128> conversionFromSI) : base(
            abbreviation,
            name,
            conversionToSI,
            conversionFromSI)
        {
        }
        
        /// <inheritdoc />
        public static SnapUnit SIBaseUnit { get; } = Meter.Per.Second.ToTheFourthPower;

        /// <inheritdoc/>
        public static SnapUnit BaseUnit { get; } = SIBaseUnit;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(length: 1, time: -4);

        /// <summary>
        /// Creates a Snap unit from the specified Length and Time units.
        /// </summary>
        /// <param name="length"></param>
        /// <param name="time"></param>
        /// <returns></returns>
        public static SnapUnit CreateFrom(LengthUnit length, TimeUnit time)
        {
            return GetOrAddComposite(length, time, static (lengthUnit, timeUnit) =>
            {
                var abbreviation = $"{lengthUnit.Abbreviation}·{timeUnit.Abbreviation}⁻⁴";
                return GetOrAdd(abbreviation, abr => UnitName.Of(lengthUnit).Per(timeUnit, 4).Build(unitName => new SnapUnit(
                    abr,
                    unitName,
                    lengthUnit.FactorToBase / (timeUnit.FactorToBase * timeUnit.FactorToBase * timeUnit.FactorToBase * timeUnit.FactorToBase))));
            });
        }

        static ICompositeUnit<LengthUnit, TimeUnit> ICompositeUnit<LengthUnit, TimeUnit>.CreateFrom(LengthUnit unit1, TimeUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        static SnapUnit[] IUnitMetadata<SnapUnit>.GetDeclaredUnits()
        {
            return [];
        }

        /// <inheritdoc />
        protected override SnapUnit Create(string abbreviation, string name, Rational128 factor, Rational128 offset, bool isPrefixAllowed)
        {
            return new SnapUnit(abbreviation, name, factor);
        }

        /// <inheritdoc />
        protected override SnapUnit Create(string abbreviation, string name, Func<Rational128, Rational128> conversionToSI, Func<Rational128, Rational128> conversionFromSI)
        {
            return new SnapUnit(abbreviation, name, conversionToSI, conversionFromSI);
        }
    }
}
