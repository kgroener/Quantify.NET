using System;
using Quantify.NET.Globalization;
using Quantify.NET.Numerics;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using CompositeVelocityUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.LengthUnit,
    Quantify.NET.Quantities.Units.TimeUnit, 
    Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.LengthUnit,
        Quantify.NET.Quantities.Units.VelocityUnit>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Velocity is the rate of change of the position of an object with respect to a frame of reference.
    /// </summary>
    public sealed partial record VelocityUnit : KinematicUnit<VelocityUnit, CompositeVelocityUnitBuilder>,
        IUnitMetadata<VelocityUnit>,
        ICompositeUnit<LengthUnit, TimeUnit>
    {
        bool IUnitMetadata<VelocityUnit>.OmitValueSeparator { get; init; } = false;

        private VelocityUnit(string abbreviation, string name, Rational128 factorToBase) : base(abbreviation, name, factorToBase)
        {
        }

        private VelocityUnit(string abbreviation, string name, Func<Rational128, Rational128> conversionToSI, Func<Rational128, Rational128> conversionFromSI) : base(
            abbreviation,
            name,
            conversionToSI,
            conversionFromSI)
        {
        }

        /// <inheritdoc />
        public static VelocityUnit SIBaseUnit { get; } = Meter.Per.Second;
        /// <inheritdoc />
        public static VelocityUnit BaseUnit { get; } = SIBaseUnit;
        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new Dimensions(length: 1, time: -1);

        /// <summary>
        /// A knot (kn) is a unit of speed equal to one nautical mile per hour, commonly used in maritime and aviation contexts.
        /// </summary>
        public static VelocityUnit Knot { get; } = new VelocityUnit("kn", "knot", new Rational128(1852, 3600));

        /// <summary>
        /// Miles per hour is a unit of speed, expressing the number of international miles covered per hour.
        /// </summary>
        public static VelocityUnit MilesPerHour { get; } = new VelocityUnit("mph", "miles per hour", new Rational128(1397, 3125));

        /// <summary>
        /// Creates a new instance of <see cref="VelocityUnit"/> using the given length and time.
        /// </summary>
        /// <param name="length"></param>
        /// <param name="time"></param>
        /// <returns></returns>
        public static VelocityUnit CreateFrom(LengthUnit length, TimeUnit time)
        {
            return GetOrAddComposite(length, time, static (lengthUnit, timeUnit) =>
            {
                var abbreviation = $"{lengthUnit.Abbreviation}·{timeUnit.Abbreviation}⁻¹";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(lengthUnit).Per(timeUnit).Build(unitName => new VelocityUnit(
                        abr,
                        unitName,
                        lengthUnit.FactorToBase / timeUnit.FactorToBase)));
            });
        }

        static ICompositeUnit<LengthUnit, TimeUnit> ICompositeUnit<LengthUnit, TimeUnit>.CreateFrom(LengthUnit unit1, TimeUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        static VelocityUnit[] IUnitMetadata<VelocityUnit>.GetDeclaredUnits()
        {
            return [Knot, MilesPerHour];
        }

        static string? IUnitMetadata<VelocityUnit>.GetDeclaredUnitKey(VelocityUnit unit)
        {
            if (ReferenceEquals(unit, Knot)) return "VelocityUnit.Knot";
            if (ReferenceEquals(unit, MilesPerHour)) return "VelocityUnit.MilesPerHour";
            return null;
        }

        /// <inheritdoc />
        protected override VelocityUnit Create(string abbreviation, string name, Rational128 factor, Rational128 offset, bool isPrefixAllowed)
        {
            return new VelocityUnit(abbreviation, name, factor);
        }

        /// <inheritdoc />
        protected override VelocityUnit Create(string abbreviation, string name, Func<Rational128, Rational128> conversionToSI, Func<Rational128, Rational128> conversionFromSI)
        {
            return new VelocityUnit(abbreviation, name, conversionToSI, conversionFromSI);
        }
    }
}
