using System;
using Quantify.NET.Globalization;
using Quantify.NET.Numerics;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using CompositeCrackleUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.LengthUnit,
    Quantify.NET.Quantities.Units.TimeUnit, Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.LengthUnit, Quantify.NET.Quantities.Units.Base.Composition.FifthPowerUnitBuilder<
            Quantify.NET.Quantities.Units.LengthUnit,
            Quantify.NET.Quantities.Units.TimeUnit,
            Quantify.NET.Quantities.Units.CrackleUnit>>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Crackle is the fifth time derivative of position.
    /// </summary>
    public sealed partial record CrackleUnit :
        KinematicUnit<CrackleUnit, CompositeCrackleUnitBuilder>,
        IUnitMetadata<CrackleUnit>,
        ICompositeUnit<LengthUnit, TimeUnit>
    {
        bool IUnitMetadata<CrackleUnit>.OmitValueSeparator { get; init; } = false;


        private CrackleUnit(string abbreviation, string name, Rational128 factorToBase) : base(abbreviation, name, factorToBase)
        {
        }

        private CrackleUnit(string abbreviation, string name, Func<Rational128, Rational128> conversionToSI, Func<Rational128, Rational128> conversionFromSI) : base(
            abbreviation,
            name,
            conversionToSI,
            conversionFromSI)
        {
        }
        
        /// <inheritdoc />
        public static CrackleUnit SIBaseUnit { get; } = Meter.Per.Second.ToTheFifthPower;

        /// <inheritdoc/>
        public static CrackleUnit BaseUnit { get; } = SIBaseUnit;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(length: 1, time: -5);

        /// <inheritdoc />
        public static CrackleUnit CreateFrom(LengthUnit length, TimeUnit time)
        {
            return GetOrAddComposite(length, time, static (lengthUnit, timeUnit) =>
            {
                var abbreviation = $"{lengthUnit.Abbreviation}·{timeUnit.Abbreviation}⁻⁵";
                return GetOrAdd(abbreviation, abr => UnitName.Of(lengthUnit).Per(timeUnit, 5).Build(unitName => new CrackleUnit(
                    abr,
                    unitName,
                    lengthUnit.FactorToBase / (timeUnit.FactorToBase * timeUnit.FactorToBase * timeUnit.FactorToBase * timeUnit.FactorToBase * timeUnit.FactorToBase))));
            });
        }

        static ICompositeUnit<LengthUnit, TimeUnit> ICompositeUnit<LengthUnit, TimeUnit>.CreateFrom(LengthUnit unit1, TimeUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        static CrackleUnit[] IUnitMetadata<CrackleUnit>.GetDeclaredUnits()
        {
            return [];
        }

        /// <inheritdoc />
        protected override CrackleUnit Create(string abbreviation, string name, Rational128 factor, Rational128 offset, bool isPrefixAllowed)
        {
            return new CrackleUnit(abbreviation, name, factor);
        }

        /// <inheritdoc />
        protected override CrackleUnit Create(string abbreviation, string name, Func<Rational128, Rational128> conversionToSI, Func<Rational128, Rational128> conversionFromSI)
        {
            return new CrackleUnit(abbreviation, name, conversionToSI, conversionFromSI);
        }
    }
}
