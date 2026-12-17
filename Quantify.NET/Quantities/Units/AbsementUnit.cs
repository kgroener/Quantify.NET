using Quantify.NET.Globalization;
using Quantify.NET.Numerics;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using System;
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
        bool IUnitMetadata<AbsementUnit>.OmitValueSeparator { get; init; } = false;

        private AbsementUnit(string abbreviation, string name, Rational128 factorToBase) : base(abbreviation, name, factorToBase)
        {
        }

        private AbsementUnit(string abbreviation, string name, Func<Rational128, Rational128> conversionToSI, Func<Rational128, Rational128> conversionFromSI) : base(abbreviation, name, conversionToSI, conversionFromSI)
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
            return GetOrAddComposite(length, time, static (lengthUnit, timeUnit) =>
            {
                var abbreviation = $"{lengthUnit.Abbreviation}·{timeUnit.Abbreviation}";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(lengthUnit).And(timeUnit).Build(unitName => new AbsementUnit(
                        abr,
                        unitName,
                        lengthUnit.FactorToBase * timeUnit.FactorToBase)));
            });
        }

        static ICompositeUnit<LengthUnit, TimeUnit> ICompositeUnit<LengthUnit, TimeUnit>.CreateFrom(LengthUnit unit1, TimeUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        static AbsementUnit[] IUnitMetadata<AbsementUnit>.GetDeclaredUnits()
        {
            return [];
        }

        /// <inheritdoc />
        protected override AbsementUnit Create(string abbreviation, string name, Rational128 factor, Rational128 offset, bool isPrefixAllowed)
        {
            return new(abbreviation, name, factor);
        }

        /// <inheritdoc />
        protected override AbsementUnit Create(string abbreviation, string name, Func<Rational128, Rational128> conversionToSI, Func<Rational128, Rational128> conversionFromSI)
        {
            return new(abbreviation, name, conversionToSI, conversionFromSI);
        }
    }
}
