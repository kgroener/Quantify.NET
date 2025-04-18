using System;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using CompositeAccelerationUnitBuilder = Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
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
        KinematicUnit<AbsackleUnit, CompositeAccelerationUnitBuilder>, IUnitMetadata<AbsackleUnit>, ICompositeUnit<LengthUnit, TimeUnit>
    {
        private AbsackleUnit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        private AbsackleUnit(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI) : base(abbreviation, name, conversionToSI, conversionFromSI)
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
            var abbreviation = $"{length.Abbreviation}.{time.Abbreviation}⁶";
            return GetOrAdd(
                abbreviation,
                abr => new AbsackleUnit(
                    abr,
                    $"{length.Name} {time.Name} to the sixth power",
                    length.FactorToBase * (time.FactorToBase * time.FactorToBase * time.FactorToBase * time.FactorToBase * time.FactorToBase * time.FactorToBase),
                    false));
        }

        /// <inheritdoc/>
        static ICompositeUnit<LengthUnit, TimeUnit> ICompositeUnit<LengthUnit, TimeUnit>.CreateFrom(LengthUnit unit1, TimeUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc/>
        static AbsackleUnit[] IUnitMetadata<AbsackleUnit>.GetUnits()
        {
            return [];
        }

        /// <inheritdoc/>
        protected override AbsackleUnit Create(string abbreviation, string name, double factor, bool isPrefixAllowed)
        {
            return new(abbreviation, name, factor, isPrefixAllowed);
        }

        /// <inheritdoc/>
        protected override AbsackleUnit Create(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI)
        {
            return new(abbreviation, name, conversionToSI, conversionFromSI);
        }
    }
}
