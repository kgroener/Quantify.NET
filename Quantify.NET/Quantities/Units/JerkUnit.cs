using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using System;
using Quantify.NET.Numerics;
using CompositeJerkUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.LengthUnit,
    Quantify.NET.Quantities.Units.TimeUnit, Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.LengthUnit, Quantify.NET.Quantities.Units.Base.Composition.CubedUnitBuilder<
            Quantify.NET.Quantities.Units.LengthUnit,
            Quantify.NET.Quantities.Units.TimeUnit,
            Quantify.NET.Quantities.Units.JerkUnit>>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Represents a unit of jerk, which is the rate of change of acceleration over time.
    /// </summary>
    public sealed partial record JerkUnit : KinematicUnit<JerkUnit, CompositeJerkUnitBuilder>, IUnitMetadata<JerkUnit>, ICompositeUnit<LengthUnit, TimeUnit>
    {
        bool IUnitMetadata<JerkUnit>.OmitValueSeparator { get; init; } = false;

        private JerkUnit(string abbreviation, string name, Rational128 factorToBase) : base(abbreviation, name, factorToBase)
        {
        }

        private JerkUnit(string abbreviation, string name, Func<Rational128, Rational128> conversionToSI, Func<Rational128, Rational128> conversionFromSI) : base(abbreviation, name, conversionToSI, conversionFromSI)
        {
        }

        /// <summary>
        /// Creates a new instance of <see cref="JerkUnit"/> from the given length and time units.
        /// </summary>
        /// <param name="length"></param>
        /// <param name="time"></param>
        /// <returns></returns>
        public static JerkUnit CreateFrom(LengthUnit length, TimeUnit time)
        {
            return GetOrAddComposite(length, time, static (lengthUnit, timeUnit) =>
            {
                var abbreviation = $"{lengthUnit.Abbreviation}·{timeUnit.Abbreviation}⁻³";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(lengthUnit).Per(timeUnit, 3).Build(unitName => new JerkUnit(
                        abr,
                        unitName,
                        lengthUnit.FactorToBase / (timeUnit.FactorToBase * timeUnit.FactorToBase * timeUnit.FactorToBase))));
            });
        }

        /// <inheritdoc />
        public static JerkUnit SIBaseUnit { get; } = Meter.Per.Second.Cubed;

        /// <inheritdoc />
        public static JerkUnit BaseUnit => SIBaseUnit;

        /// <inheritdoc />
        public static Dimensions Dimensions => new Dimensions(length: 1, time: -3);

        /// <inheritdoc />
        protected override JerkUnit Create(string abbreviation, string name, Rational128 factor, Rational128 offset, bool isPrefixAllowed)
        {
            return new JerkUnit(abbreviation, name, factor);
        }

        /// <inheritdoc />
        protected override JerkUnit Create(string abbreviation, string name, Func<Rational128, Rational128> conversionToSI, Func<Rational128, Rational128> conversionFromSI)
        {
            return new JerkUnit(abbreviation, name, conversionToSI, conversionFromSI);
        }

        static ICompositeUnit<LengthUnit, TimeUnit> ICompositeUnit<LengthUnit, TimeUnit>.CreateFrom(LengthUnit unit1, TimeUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        static JerkUnit[] IUnitMetadata<JerkUnit>.GetDeclaredUnits()
        {
            return [];
        }
    }
}
