using System;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using CompositeAccelerationUnitBuilder = Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
    Quantify.NET.Quantities.Units.LengthUnit, Quantify.NET.Quantities.Units.Base.Composition.FourthPowerUnitBuilder<
        Quantify.NET.Quantities.Units.LengthUnit,
        Quantify.NET.Quantities.Units.TimeUnit,
        Quantify.NET.Quantities.Units.AbserkUnit>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Abserk is the fourth time-integral of displacement
    /// </summary>
    public sealed partial record AbserkUnit : 
        KinematicUnit<AbserkUnit, CompositeAccelerationUnitBuilder>, IUnitMetadata<AbserkUnit>, ICompositeUnit<LengthUnit, TimeUnit>
    {
        private AbserkUnit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        private AbserkUnit(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI) : base(abbreviation, name, conversionToSI, conversionFromSI)
        {
        }
        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(length: 1, time: 4);

        /// <inheritdoc />
        public static AbserkUnit SIBaseUnit { get; } = Meter.Second.ToTheFourthPower;

        /// <inheritdoc/>
        public static AbserkUnit BaseUnit { get; } = SIBaseUnit;

        /// <inheritdoc />
        public static AbserkUnit CreateFrom(LengthUnit length, TimeUnit time)
        {
            var abbreviation = $"{length.Abbreviation}.{time.Abbreviation}⁴";
            return GetOrAdd(
                abbreviation,
                abr => new AbserkUnit(
                    abr,
                    $"{length.Name} {time.Name} to the fourth power",
                    length.FactorToBase * (time.FactorToBase * time.FactorToBase * time.FactorToBase * time.FactorToBase),
                    false));
        }

        static AbserkUnit[] IUnitMetadata<AbserkUnit>.GetUnits()
        {
            return [];
        }

        static ICompositeUnit<LengthUnit, TimeUnit> ICompositeUnit<LengthUnit, TimeUnit>.CreateFrom(LengthUnit unit1, TimeUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc />
        protected override AbserkUnit Create(string abbreviation, string name, double factor, bool isPrefixAllowed)
        {
            return Create(abbreviation, name, factor, isPrefixAllowed);
        }

        /// <inheritdoc />
        protected override AbserkUnit Create(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI)
        {
            return Create(abbreviation, name, conversionToSI, conversionFromSI);
        }
    }
}
