using System;
using Quantify.NET.Numerics;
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
        private AbselerationUnit(string abbreviation, string name, Rational128 factorToBase) : base(abbreviation, name, factorToBase)
        {
        }

        private AbselerationUnit(string abbreviation, string name, Func<Rational128, Rational128> conversionToSI, Func<Rational128, Rational128> conversionFromSI) : base(abbreviation, name, conversionToSI, conversionFromSI)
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
                    length.FactorToBase * (time.FactorToBase * time.FactorToBase * time.FactorToBase)));
        }

        static ICompositeUnit<LengthUnit, TimeUnit> ICompositeUnit<LengthUnit, TimeUnit>.CreateFrom(LengthUnit unit1, TimeUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        static AbselerationUnit[] IUnitMetadata<AbselerationUnit>.GetDeclaredUnits()
        {
            return [];
        }

        /// <inheritdoc />
        protected override AbselerationUnit Create(string abbreviation, string name, Rational128 factor, Rational128 offset, bool isPrefixAllowed)
        {
            return new(abbreviation, name, factor);
        }

        /// <inheritdoc />
        protected override AbselerationUnit Create(string abbreviation, string name, Func<Rational128, Rational128> conversionToSI, Func<Rational128, Rational128> conversionFromSI)
        {
            return new(abbreviation, name, conversionToSI, conversionFromSI);
        }
    }
}
