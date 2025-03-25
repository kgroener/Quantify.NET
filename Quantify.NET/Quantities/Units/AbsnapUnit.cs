using System;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using CompositeAccelerationUnitBuilder = Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
    Quantify.NET.Quantities.Units.LengthUnit, Quantify.NET.Quantities.Units.Base.Composition.FifthPowerUnitBuilder<
        Quantify.NET.Quantities.Units.LengthUnit,
        Quantify.NET.Quantities.Units.TimeUnit,
        Quantify.NET.Quantities.Units.AbsnapUnit>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Absnap is the fifth time-integral of displacement
    /// </summary>
    public sealed partial record AbsnapUnit : 
        KinematicUnit<AbsnapUnit, CompositeAccelerationUnitBuilder>, IUnitMetadata<AbsnapUnit>, ICompositeUnit<LengthUnit, TimeUnit>
    {
        private AbsnapUnit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        private AbsnapUnit(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI) : base(abbreviation, name, conversionToSI, conversionFromSI)
        {
        }
        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(length: 1, time: 5);

        /// <inheritdoc />
        public static AbsnapUnit SIBaseUnit { get; } = Meter.Second.ToTheFifthPower;

        /// <inheritdoc/>
        public static AbsnapUnit BaseUnit { get; } = SIBaseUnit;

        /// <inheritdoc />
        public static AbsnapUnit CreateFrom(LengthUnit length, TimeUnit time)
        {
            var abbreviation = $"{length.Abbreviation}.{time.Abbreviation}⁵";
            return GetOrAdd(
                abbreviation,
                abr => new AbsnapUnit(
                    abr,
                    $"{length.Name} {time.Name} to the fifth power",
                    length.FactorToBase * (time.FactorToBase * time.FactorToBase * time.FactorToBase * time.FactorToBase * time.FactorToBase),
                    false));
        }

        static ICompositeUnit<LengthUnit, TimeUnit> ICompositeUnit<LengthUnit, TimeUnit>.CreateFrom(LengthUnit unit1, TimeUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        static AbsnapUnit[] IUnitMetadata<AbsnapUnit>.GetUnits()
        {
            return [];
        }
        /// <inheritdoc />
        protected override AbsnapUnit Create(string abbreviation, string name, double factor, bool isPrefixAllowed)
        {
            return Create(abbreviation, name, factor, isPrefixAllowed);
        }

        /// <inheritdoc />
        protected override AbsnapUnit Create(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI)
        {
            return Create(abbreviation, name, conversionToSI, conversionFromSI);
        }
    }
}
