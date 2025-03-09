using System;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using CompositeVelocityUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.LengthUnit,
    Quantify.NET.Quantities.Units.TimeUnit, Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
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
        private VelocityUnit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        public static VelocityUnit SIBaseUnit => Meter.Per.Second;
        public static Dimensions Dimensions { get; } = new Dimensions(length: 1, time: -1);

        public static VelocityUnit MilesPerHour { get; } = new VelocityUnit("mph", "miles per hour", 0.44704, false);

        public static VelocityUnit CreateFrom(LengthUnit length, TimeUnit time)
        {
            var abbreviation = $"{length.Abbreviation}.{time.Abbreviation}⁻¹";
            return GetOrAdd(
                abbreviation,
                abr => new VelocityUnit(
                    abr,
                    $"{length.Name} per {time.Name}",
                    length.FactorToBase / time.FactorToBase,
                    false));
        }

        static ICompositeUnit<LengthUnit, TimeUnit> ICompositeUnit<LengthUnit, TimeUnit>.CreateFrom(LengthUnit unit1, TimeUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        static VelocityUnit[] IUnitMetadata<VelocityUnit>.GetUnits()
        {
            return [MilesPerHour];
        }

        protected override VelocityUnit Create(string abbreviation, string name, double factor, bool isPrefixAllowed)
        {
            return Create(abbreviation, name, factor, isPrefixAllowed);
        }

        protected override VelocityUnit Create(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI)
        {
            return Create(abbreviation, name, conversionToSI, conversionFromSI);
        }
    }
}
