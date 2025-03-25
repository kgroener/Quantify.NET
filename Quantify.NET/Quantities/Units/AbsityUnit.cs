using System;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using CompositeAccelerationUnitBuilder = Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
    Quantify.NET.Quantities.Units.LengthUnit, Quantify.NET.Quantities.Units.Base.Composition.SquaredUnitBuilder<
        Quantify.NET.Quantities.Units.LengthUnit,
        Quantify.NET.Quantities.Units.TimeUnit,
        Quantify.NET.Quantities.Units.AbsityUnit>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Absity is the second time-integral of displacement
    /// </summary>
    public sealed partial record AbsityUnit : 
        KinematicUnit<AbsityUnit, CompositeAccelerationUnitBuilder>, IUnitMetadata<AbsityUnit>, ICompositeUnit<LengthUnit, TimeUnit>
    {
        private AbsityUnit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        private AbsityUnit(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI) : base(abbreviation, name, conversionToSI, conversionFromSI)
        {
        }
        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(length: 1, time: 2);

        /// <inheritdoc />
        public static AbsityUnit SIBaseUnit { get; } = Meter.Second.Squared;

        /// <inheritdoc/>
        public static AbsityUnit BaseUnit { get; } = SIBaseUnit;

        /// <inheritdoc />
        public static AbsityUnit CreateFrom(LengthUnit length, TimeUnit time)
        {
            var abbreviation = $"{length.Abbreviation}.{time.Abbreviation}²";
            return GetOrAdd(
                abbreviation,
                abr => new AbsityUnit(
                    abr,
                    $"{length.Name} {time.Name} squared",
                    length.FactorToBase * (time.FactorToBase * time.FactorToBase),
                    false));
        }

        static ICompositeUnit<LengthUnit, TimeUnit> ICompositeUnit<LengthUnit, TimeUnit>.CreateFrom(LengthUnit unit1, TimeUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        static AbsityUnit[] IUnitMetadata<AbsityUnit>.GetUnits()
        {
            return [];
        }

        /// <inheritdoc />
        protected override AbsityUnit Create(string abbreviation, string name, double factor, bool isPrefixAllowed)
        {
            return Create(abbreviation, name, factor, isPrefixAllowed);
        }

        /// <inheritdoc />
        protected override AbsityUnit Create(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI)
        {
            return Create(abbreviation, name, conversionToSI, conversionFromSI);
        }
    }
}
