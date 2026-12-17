using System;
using Quantify.NET.Globalization;
using Quantify.NET.Numerics;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using CompositePopUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.LengthUnit,
    Quantify.NET.Quantities.Units.TimeUnit, Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.LengthUnit, Quantify.NET.Quantities.Units.Base.Composition.SixthPowerUnitBuilder<
            Quantify.NET.Quantities.Units.LengthUnit,
            Quantify.NET.Quantities.Units.TimeUnit,
            Quantify.NET.Quantities.Units.PopUnit>>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Pop is the sixth time derivative of position.
    /// </summary>
    public sealed partial record PopUnit :
        KinematicUnit<PopUnit, CompositePopUnitBuilder>,
        IUnitMetadata<PopUnit>,
        ICompositeUnit<LengthUnit, TimeUnit>
    {
        bool IUnitMetadata<PopUnit>.OmitValueSeparator { get; init; } = false;

        private PopUnit(string abbreviation, string name, Rational128 factorToBase) : base(abbreviation, name, factorToBase)
        {
        }

        private PopUnit(string abbreviation, string name, Func<Rational128, Rational128> conversionToSI, Func<Rational128, Rational128> conversionFromSI) : base(
            abbreviation,
            name,
            conversionToSI,
            conversionFromSI)
        {
        }
        
        /// <inheritdoc />
        public static PopUnit SIBaseUnit { get; } = Meter.Per.Second.ToTheSixthPower;

        /// <inheritdoc/>
        public static PopUnit BaseUnit { get; } = SIBaseUnit;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(length: 1, time: -6);

        /// <summary>
        /// Creates a Pop unit from the specified Length and Time units.
        /// </summary>
        /// <param name="length"></param>
        /// <param name="time"></param>
        /// <returns></returns>
        public static PopUnit CreateFrom(LengthUnit length, TimeUnit time)
        {
            return GetOrAddComposite(length, time, static (lengthUnit, timeUnit) =>
            {
                var abbreviation = $"{lengthUnit.Abbreviation}·{timeUnit.Abbreviation}⁻⁶";
                return GetOrAdd(abbreviation, abr => UnitName.Of(lengthUnit).Per(timeUnit, 6).Build(unitName => new PopUnit(
                    abr,
                    unitName,
                    lengthUnit.FactorToBase / (timeUnit.FactorToBase * timeUnit.FactorToBase * timeUnit.FactorToBase * timeUnit.FactorToBase * timeUnit.FactorToBase * timeUnit.FactorToBase))));
            });
        }

        static ICompositeUnit<LengthUnit, TimeUnit> ICompositeUnit<LengthUnit, TimeUnit>.CreateFrom(LengthUnit unit1, TimeUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        static PopUnit[] IUnitMetadata<PopUnit>.GetDeclaredUnits()
        {
            return [];
        }

        /// <inheritdoc />
        protected override PopUnit Create(string abbreviation, string name, Rational128 factor, Rational128 offset, bool isPrefixAllowed)
        {
            return new PopUnit(abbreviation, name, factor);
        }

        /// <inheritdoc />
        protected override PopUnit Create(string abbreviation, string name, Func<Rational128, Rational128> conversionToSI, Func<Rational128, Rational128> conversionFromSI)
        {
            return new PopUnit(abbreviation, name, conversionToSI, conversionFromSI);
        }
    }
}
