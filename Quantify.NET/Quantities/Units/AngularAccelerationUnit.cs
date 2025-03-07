using System;
using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using static Quantify.NET.Quantities.Units.AngleUnit;
using static Quantify.NET.Quantities.Units.AngularAccelerationUnit;
using CompositeAngularAccelerationUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.AngleUnit,
    Quantify.NET.Quantities.Units.TimeUnit, Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.AngleUnit, Quantify.NET.Quantities.Units.Base.Composition.SquaredUnitBuilder<
            Quantify.NET.Quantities.Units.AngleUnit,
            Quantify.NET.Quantities.Units.TimeUnit,
            Quantify.NET.Quantities.Units.AngularAccelerationUnit>>>;

namespace Quantify.NET.Quantities.Units
{
    public sealed record AngularAccelerationUnit : PrefixableUnit<AngularAccelerationUnit, PrefixedAngularAccelerationUnitBuilder<CompositeAngularAccelerationUnitBuilder>,
                                                       IPrefixableAngleUnits<CompositeAngularAccelerationUnitBuilder>>,
                                                   IUnitMetadata<AngularAccelerationUnit>,
                                                   ICompositeUnit<AngleUnit, TimeUnit>
    {
        /// <inheritdoc />
        private AngularAccelerationUnit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        /// <inheritdoc />
        private AngularAccelerationUnit(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI) : base(
            abbreviation,
            name,
            conversionToSI,
            conversionFromSI)
        {
        }

        public static CompositeAngularAccelerationUnitBuilder Arcminute => AngleUnit.Arcminute;
        public static CompositeAngularAccelerationUnitBuilder Arcsecond => AngleUnit.Arcsecond;
        public static CompositeAngularAccelerationUnitBuilder BinaryDegree => AngleUnit.BinaryDegree;
        public static CompositeAngularAccelerationUnitBuilder Degree => AngleUnit.Degree;
        public static CompositeAngularAccelerationUnitBuilder Grad => AngleUnit.Grad;
        public static CompositeAngularAccelerationUnitBuilder HourAngle => AngleUnit.HourAngle;
        public static CompositeAngularAccelerationUnitBuilder Point => AngleUnit.Point;
        public static CompositeAngularAccelerationUnitBuilder Quadrant => AngleUnit.Quadrant;

        public static CompositeAngularAccelerationUnitBuilder Radian => AngleUnit.Radian;
        public static CompositeAngularAccelerationUnitBuilder Turn => AngleUnit.Turn;

        /// <inheritdoc />
        static ICompositeUnit<AngleUnit, TimeUnit> ICompositeUnit<AngleUnit, TimeUnit>.Create(AngleUnit unit1, TimeUnit unit2)
        {
            return Create(unit1, unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out AngleUnit? unit1, [NotNullWhen(true)] out TimeUnit? unit2)
        {
            return TryGetComponents<AngleUnit, TimeUnit>(out unit1, out unit2);
        }

        /// <inheritdoc />
        public static AngularAccelerationUnit SIBaseUnit => Radian.Per.Second.Squared;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(ratio: 1, time: -2);

        public static AngularAccelerationUnit Create(AngleUnit angle, TimeUnit time)
        {
            var abbreviation = $"{angle.Abbreviation}.{time.Abbreviation}⁻²";
            return GetOrAdd(
                abbreviation,
                abr => new AngularAccelerationUnit(
                    abr,
                    $"{angle.Name} per {time.Name} squared",
                    angle.FactorToBase / (time.FactorToBase * time.FactorToBase),
                    false));
        }


        /// <inheritdoc />
        protected override AngularAccelerationUnit Create(string abbreviation, string name, double factor, bool isPrefixAllowed)
        {
            return new AngularAccelerationUnit(abbreviation, name, factor, isPrefixAllowed);
        }

        /// <inheritdoc />
        protected override AngularAccelerationUnit Create(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI)
        {
            return new AngularAccelerationUnit(abbreviation, name, conversionToSI, conversionFromSI);
        }

        public class PrefixedAngularAccelerationUnitBuilder<TCompositeBuilder> :
            IPrefixedUnitBuilder<PrefixedAngularAccelerationUnitBuilder<TCompositeBuilder>, IPrefixableAngleUnits<TCompositeBuilder>>,
            IPrefixableAngleUnits<TCompositeBuilder>
            where TCompositeBuilder : ICompositeUnitBuilder<TCompositeBuilder, AngleUnit, TimeUnit>
        {
            private readonly MetricUnitPrefix _prefix;

            private PrefixedAngularAccelerationUnitBuilder(MetricUnitPrefix prefix)
            {
                _prefix = prefix;
            }

            /// <inheritdoc />
            public TCompositeBuilder Radian => TCompositeBuilder.Create(AngleUnit.Radian.GetPrefixedUnit(_prefix));

            /// <inheritdoc />
            public TCompositeBuilder Degree => TCompositeBuilder.Create(AngleUnit.Degree.GetPrefixedUnit(_prefix));

            /// <inheritdoc />
            public TCompositeBuilder Grad => TCompositeBuilder.Create(AngleUnit.Grad.GetPrefixedUnit(_prefix));

            public static IPrefixableAngleUnits<TCompositeBuilder> Create(MetricUnitPrefix prefix)
            {
                return new PrefixedAngularAccelerationUnitBuilder<TCompositeBuilder>(prefix);
            }
        }
    }
}