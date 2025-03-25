using System;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using CompositeAccelerationUnitBuilder = Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
    Quantify.NET.Quantities.Units.LengthUnit, Quantify.NET.Quantities.Units.Base.Composition.CubedUnitBuilder<
        Quantify.NET.Quantities.Units.LengthUnit,
        Quantify.NET.Quantities.Units.TimeUnit,
        Quantify.NET.Quantities.Units.AbselerationUnit>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Abseleration is the third time-integral of displacement
    /// </summary>
    public sealed partial record AbselerationUnit : KinematicUnit<AbselerationUnit, CompositeAccelerationUnitBuilder>, IUnitMetadata<AbselerationUnit>, ICompositeUnit<LengthUnit, TimeUnit>
    {
        private AbselerationUnit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        private AbselerationUnit(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI) : base(abbreviation, name, conversionToSI, conversionFromSI)
        {
        }
        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(length: 1, time: 3);

        /// <inheritdoc />
        public static AbselerationUnit SIBaseUnit { get; } = Meter.Second.Cubed;

        /// <inheritdoc/>
        public static AbselerationUnit BaseUnit { get; } = SIBaseUnit;

        /// <inheritdoc />
        public static AbselerationUnit CreateFrom(LengthUnit length, TimeUnit time)
        {
            var abbreviation = $"{length.Abbreviation}.{time.Abbreviation}³";
            return GetOrAdd(
                abbreviation,
                abr => new AbselerationUnit(
                    abr,
                    $"{length.Name} {time.Name} cubed",
                    length.FactorToBase * (time.FactorToBase * time.FactorToBase * time.FactorToBase),
                    false));
        }

        static ICompositeUnit<LengthUnit, TimeUnit> ICompositeUnit<LengthUnit, TimeUnit>.CreateFrom(LengthUnit unit1, TimeUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        static AbselerationUnit[] IUnitMetadata<AbselerationUnit>.GetUnits()
        {
            return [];
        }

        /// <inheritdoc />
        protected override AbselerationUnit Create(string abbreviation, string name, double factor, bool isPrefixAllowed)
        {
            return Create(abbreviation, name, factor, isPrefixAllowed);
        }

        /// <inheritdoc />
        protected override AbselerationUnit Create(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI)
        {
            return Create(abbreviation, name, conversionToSI, conversionFromSI);
        }
    }
}
