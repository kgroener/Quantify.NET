using Quantify.NET.Globalization;
using Quantify.NET.Numerics;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using System;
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
        bool IUnitMetadata<AbsityUnit>.OmitValueSeparator { get; init; } = false;

        private AbsityUnit(string abbreviation, string name, Rational128 factorToBase) : base(abbreviation, name, factorToBase)
        {
        }

        private AbsityUnit(string abbreviation, string name, Func<Rational128, Rational128> conversionToSI, Func<Rational128, Rational128> conversionFromSI) : base(abbreviation, name, conversionToSI, conversionFromSI)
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
            return GetOrAddComposite(length, time, static (lengthUnit, timeUnit) =>
            {
                var abbreviation = $"{lengthUnit.Abbreviation}·{timeUnit.Abbreviation}²";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(lengthUnit).And(timeUnit, 2).Build(unitName => new AbsityUnit(
                        abr,
                        unitName,
                        lengthUnit.FactorToBase * (timeUnit.FactorToBase * timeUnit.FactorToBase))));
            });
        }

        static ICompositeUnit<LengthUnit, TimeUnit> ICompositeUnit<LengthUnit, TimeUnit>.CreateFrom(LengthUnit unit1, TimeUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        static AbsityUnit[] IUnitMetadata<AbsityUnit>.GetDeclaredUnits()
        {
            return [];
        }

        /// <inheritdoc />
        protected override AbsityUnit Create(string abbreviation, string name, Rational128 factor, Rational128 offset, bool isPrefixAllowed)
        {
            return new(abbreviation, name, factor);
        }

        /// <inheritdoc />
        protected override AbsityUnit Create(string abbreviation, string name, Func<Rational128, Rational128> conversionToSI, Func<Rational128, Rational128> conversionFromSI)
        {
            return new(abbreviation, name, conversionToSI, conversionFromSI);
        }
    }
}
