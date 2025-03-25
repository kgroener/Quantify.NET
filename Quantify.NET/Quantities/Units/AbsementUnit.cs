using System;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using CompositeAbsementUnitBuilder = Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
    Quantify.NET.Quantities.Units.LengthUnit,
    Quantify.NET.Quantities.Units.AbsementUnit>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    ///     Absement is the first time-integral of displacement
    /// </summary>
    public sealed partial record AbsementUnit : KinematicUnit<AbsementUnit, CompositeAbsementUnitBuilder>, IUnitMetadata<AbsementUnit>, ICompositeUnit<LengthUnit, TimeUnit>
    {
        private AbsementUnit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        private AbsementUnit(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI) : base(abbreviation, name, conversionToSI, conversionFromSI)
        {
        }
        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(length: 1, time: 1);

        /// <inheritdoc />
        public static AbsementUnit SIBaseUnit { get; } = Meter.Second;

        /// <inheritdoc/>
        public static AbsementUnit BaseUnit { get; } = SIBaseUnit;

        /// <inheritdoc />
        public static AbsementUnit CreateFrom(LengthUnit length, TimeUnit time)
        {
            var abbreviation = $"{length.Abbreviation}.{time.Abbreviation}";
            return GetOrAdd(
                abbreviation,
                abr => new AbsementUnit(
                    abr,
                    $"{length.Name} {time.Name}",
                    length.FactorToBase * time.FactorToBase,
                    false));
        }

        static ICompositeUnit<LengthUnit, TimeUnit> ICompositeUnit<LengthUnit, TimeUnit>.CreateFrom(LengthUnit unit1, TimeUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        static AbsementUnit[] IUnitMetadata<AbsementUnit>.GetUnits()
        {
            return [];
        }

        /// <inheritdoc />
        protected override AbsementUnit Create(string abbreviation, string name, double factor, bool isPrefixAllowed)
        {
            return Create(abbreviation, name, factor, isPrefixAllowed);
        }

        /// <inheritdoc />
        protected override AbsementUnit Create(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI)
        {
            return Create(abbreviation, name, conversionToSI, conversionFromSI);
        }
    }
}
