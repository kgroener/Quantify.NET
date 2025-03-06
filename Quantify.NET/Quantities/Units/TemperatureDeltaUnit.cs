using System;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.SI;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using static Quantify.NET.Quantities.Units.TemperatureDeltaUnit;

namespace Quantify.NET.Quantities.Units
{
    public sealed record TemperatureDeltaUnit : PrefixableUnit<TemperatureDeltaUnit, CompositeUnitBuilder<None, TemperatureDeltaUnit>, IPrefixableTemperatureDeltaUnits<TemperatureDeltaUnit>>,
                                                IUnitMetadata<TemperatureDeltaUnit>,
                                                IDeltaUnit<TemperatureDeltaUnit, TemperatureUnit>

    {
        private TemperatureDeltaUnit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        private TemperatureDeltaUnit(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI) : base(
            abbreviation,
            name,
            conversionToSI,
            conversionFromSI)
        {
        }

        protected override TemperatureDeltaUnit Create(string abbreviation, string name, double factor, bool isPrefixAllowed)
        {
            return new TemperatureDeltaUnit(abbreviation, name, factor, isPrefixAllowed);
        }

        /// <inheritdoc />
        protected override TemperatureDeltaUnit Create(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI)
        {
            return new TemperatureDeltaUnit(abbreviation, name, conversionToSI, conversionFromSI);
        }

        public static TemperatureDeltaUnit SIBaseUnit => Kelvin;
        public static Dimensions Dimensions { get; } = new(temperature: 1);

        /// <summary>
        ///     The Kelvin (K) is the base unit of temperature in the International System of Units (SI). A zero on the Kelvin
        ///     scale is equal to absolute zero. A temperature difference of one in the Kelvin scale is equal to a temperature
        ///     difference of one in the Celsius scale.
        /// </summary>
        public static TemperatureDeltaUnit Kelvin { get; } = new("K", "Kelvin", 1, true);

        /// <summary>
        ///     The degree Celsius (°C) is a temperature scale on which the freezing point of water is at 0°, and the boiling point
        ///     is at 100°. The Celsius scale is the most widely used temperature scale in the world.
        /// </summary>
        public static TemperatureDeltaUnit DegreesCelsius { get; } = new("°C", "degree Celsius", 1, false);

        /// <summary>
        ///     The degree Fahrenheit (°F) is a temperature scale on which the freezing point of water is at 32°, and the boiling
        ///     point is at 212°.
        /// </summary>
        public static TemperatureDeltaUnit DegreesFahrenheit { get; } = new("°F", "degree Fahrenheit", 5d / 9d, false);

        /// <summary>
        ///     The degree Rankine (°R) is a temperature scale on which the freezing point of water is at 491.67°, and the boiling
        ///     point is at 671.67°. Similar to the Kelvin scale, zero on the Rankine scale is absolute zero, but a temperature
        ///     difference of one Rankine degree is defined as equal to one Fahrenheit degree.
        /// </summary>
        [UnitAlias("°Ra")]
        public static TemperatureDeltaUnit DegreesRankine { get; } = new("°R", "degree Rankine", 5 / 9d, false);

        /// <summary>
        ///     The degree Rømer (°Rø) is a temperature scale on which the freezing point of water is at 7.5°, and the boiling
        ///     point is at 60°.
        /// </summary>
        public static TemperatureDeltaUnit DegreesRømer { get; } = new("°Rø", "degree Rømer", 40 / 21d, false);

        /// <summary>
        ///     The degree Réaumur (°Ré) is a temperature scale on which the freezing point of water is at 0°, and the boiling
        ///     point is at 80°.
        /// </summary>
        public static TemperatureDeltaUnit DegreesRéaumur { get; } = new("°Ré", "degree Réamur", 5 / 4d, false);

        /// <summary>
        ///     The degree Delisle (°D) is a temperature scale on which the boiling point of water is at 0°, and the freezing point
        ///     is at 150°. Unlike most other temperature scales, higher measurements in degrees Delisle are colder, while lower
        ///     measurements are warmer.
        /// </summary>
        public static TemperatureDeltaUnit DegreesDelisle { get; } = new("°D", "degree Delisle", -2 / 3d, false);

        /// <summary>
        ///     The degree Newton (°N) is a temperature scale on which the freezing point of water is at 0°, and the boiling point
        ///     is at 33°.
        /// </summary>
        public static TemperatureDeltaUnit DegreesNewton { get; } = new("°N", "degree Newton", 100 / 33d, false);

        public sealed class CompositeUnitBuilder<TUnitIn, TCompositeUnit> :
            PrefixedCompositeUnitBuilder<TemperatureDeltaUnit, IPrefixableTemperatureDeltaUnits<TCompositeUnit>>,
            IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, IPrefixableTemperatureDeltaUnits<TCompositeUnit>>,
            ICompositeUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, TUnitIn, TemperatureDeltaUnit>,
            IPrefixableTemperatureDeltaUnits<TCompositeUnit>
            where TCompositeUnit : ICompositeUnit<TUnitIn, TemperatureDeltaUnit>
            where TUnitIn : IUnitMetadata<TUnitIn>
        {
            private readonly TUnitIn _precedingUnit;
            private MetricUnitPrefix _prefix = MetricUnitPrefix.None;

            private CompositeUnitBuilder(TUnitIn precedingUnit)
            {
                _precedingUnit = precedingUnit;
            }

            private CompositeUnitBuilder(MetricUnitPrefix prefix)
            {
                if (typeof(TUnitIn) != typeof(None))
                {
                    throw new InvalidOperationException("Expected a None unit as preceding unit.");
                }

                _precedingUnit = default!;
                _prefix = prefix;
            }

            public TCompositeUnit Kelvin => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, TemperatureDeltaUnit.Kelvin.GetPrefixedUnit(_prefix));

            public static CompositeUnitBuilder<TUnitIn, TCompositeUnit> Create(TUnitIn precedingUnit)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(precedingUnit);
            }

            static IPrefixableTemperatureDeltaUnits<TCompositeUnit> IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, IPrefixableTemperatureDeltaUnits<TCompositeUnit>>.Create(
                MetricUnitPrefix prefix)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(prefix);
            }

            public override IPrefixableTemperatureDeltaUnits<TCompositeUnit> Create(MetricUnitPrefix prefix)
            {
                _prefix = prefix;
                return this;
            }

            public static implicit operator CompositeUnitBuilder<TUnitIn, TCompositeUnit>(TUnitIn unit)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(unit);
            }
        }

        public interface IPrefixableTemperatureDeltaUnits<out TCompositeUnit>
        {
            TCompositeUnit Kelvin { get; }
        }

        /// <inheritdoc />
        public static TemperatureDeltaUnit Create(TemperatureUnit unit)
        {
            return Parse(unit.Abbreviation);
        }
    }
}
