using Quantify.NET.Quantities.SI;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using System;

using CompositeAccelerationUnitBuilder =
    Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.LengthUnit, Quantify.NET.Quantities.Units.Base.Composition.FourthPowerUnitBuilder<
            Quantify.NET.Quantities.Units.LengthUnit,
            Quantify.NET.Quantities.Units.TimeUnit,
            Quantify.NET.Quantities.Units.AbserkUnit>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Abserk is the fourth time-integral of displacement
    /// </summary>
    public sealed record AbserkUnit : 
        KinematicUnit<AbserkUnit, CompositeAccelerationUnitBuilder>, IUnitMetadata<AbserkUnit>, ICompositeUnit<LengthUnit, TimeUnit>
    {
        public AbserkUnit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        public AbserkUnit(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI) : base(abbreviation, name, conversionToSI, conversionFromSI)
        {
        }
        public static Dimensions Dimensions { get; } = new(length: 1, time: 4);

        public static AbserkUnit SIBaseUnit => Meter.Second.ToTheFourthPower;

        public static AbserkUnit Create(LengthUnit length, TimeUnit time)
        {
            return new AbserkUnit(
                $"{length.Abbreviation}.{time.Abbreviation}⁶",
                $"{length.Name} {time.Name} to the fourth power",
                length.FactorToBase * (time.FactorToBase * time.FactorToBase * time.FactorToBase * time.FactorToBase),
                false);
        }

        static ICompositeUnit<LengthUnit, TimeUnit> ICompositeUnit<LengthUnit, TimeUnit>.Create(LengthUnit unit1, TimeUnit unit2)
        {
            return Create(unit1, unit2);
        }

        protected override AbserkUnit Create(string abbreviation, string name, double factor, bool isPrefixAllowed)
        {
            return Create(abbreviation, name, factor, isPrefixAllowed);
        }

        protected override AbserkUnit Create(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI)
        {
            return Create(abbreviation, name, conversionToSI, conversionFromSI);
        }
    }
}
