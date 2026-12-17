using Quantify.NET.Globalization;
using Quantify.NET.Numerics;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using System;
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
        bool IUnitMetadata<AbsnapUnit>.OmitValueSeparator { get; init; } = false;

        private AbsnapUnit(string abbreviation, string name, Rational128 factorToBase) : base(abbreviation, name, factorToBase)
        {
        }

        private AbsnapUnit(string abbreviation, string name, Func<Rational128, Rational128> conversionToSI, Func<Rational128, Rational128> conversionFromSI) : base(abbreviation, name, conversionToSI, conversionFromSI)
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
            return GetOrAddComposite(length, time, static (lengthUnit, timeUnit) =>
            {
                var abbreviation = $"{lengthUnit.Abbreviation}·{timeUnit.Abbreviation}⁵";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(lengthUnit).And(timeUnit, 5).Build(unitName => new AbsnapUnit(
                        abr,
                        unitName,
                        lengthUnit.FactorToBase * (timeUnit.FactorToBase * timeUnit.FactorToBase * timeUnit.FactorToBase * timeUnit.FactorToBase * timeUnit.FactorToBase))));
            });
        }

        static ICompositeUnit<LengthUnit, TimeUnit> ICompositeUnit<LengthUnit, TimeUnit>.CreateFrom(LengthUnit unit1, TimeUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        static AbsnapUnit[] IUnitMetadata<AbsnapUnit>.GetDeclaredUnits()
        {
            return [];
        }
        /// <inheritdoc />
        protected override AbsnapUnit Create(string abbreviation, string name, Rational128 factor, Rational128 offset, bool isPrefixAllowed)
        {
            return new(abbreviation, name, factor);
        }

        /// <inheritdoc />
        protected override AbsnapUnit Create(string abbreviation, string name, Func<Rational128, Rational128> conversionToSI, Func<Rational128, Rational128> conversionFromSI)
        {
            return new(abbreviation, name, conversionToSI, conversionFromSI);
        }
    }
}
