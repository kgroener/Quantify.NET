using System;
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
        private PopUnit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        private PopUnit(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI) : base(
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
            var abbreviation = $"{length.Abbreviation}.{time.Abbreviation}⁻⁶";
            return GetOrAdd(abbreviation, abr => new PopUnit(
                abr,
                $"{length.Name} per {time.Name} to the sixth power",
                length.FactorToBase / (time.FactorToBase * time.FactorToBase * time.FactorToBase * time.FactorToBase * time.FactorToBase * time.FactorToBase),
                false));
        }

        static ICompositeUnit<LengthUnit, TimeUnit> ICompositeUnit<LengthUnit, TimeUnit>.CreateFrom(LengthUnit unit1, TimeUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        static PopUnit[] IUnitMetadata<PopUnit>.GetUnits()
        {
            return [];
        }

        /// <inheritdoc />
        protected override PopUnit Create(string abbreviation, string name, double factor, bool isPrefixAllowed)
        {
            return new PopUnit(abbreviation, name, factor, isPrefixAllowed);
        }

        /// <inheritdoc />
        protected override PopUnit Create(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI)
        {
            return new PopUnit(abbreviation, name, conversionToSI, conversionFromSI);
        }
    }
}
