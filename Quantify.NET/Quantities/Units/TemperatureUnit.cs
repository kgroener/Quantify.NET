using System;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.SI;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using static Quantify.NET.Quantities.Units.TemperatureUnit;

namespace Quantify.NET.Quantities.Units
{
    public sealed record TemperatureUnit : PrefixableUnit<TemperatureUnit, CompositeUnitBuilder<None, TemperatureUnit>, IPrefixableTemperatureUnits<TemperatureUnit>>,
        IUnitMetadata<TemperatureUnit>
    {
        private TemperatureUnit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        private TemperatureUnit(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI) : base(abbreviation, name, conversionToSI, conversionFromSI)
        {
        }

        protected override TemperatureUnit Create(string abbreviation, string name, double factor, bool isPrefixAllowed)
        {
            return new TemperatureUnit(abbreviation, name, factor, isPrefixAllowed);
        }

        /// <inheritdoc />
        protected override TemperatureUnit Create(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI)
        {
            return new TemperatureUnit(abbreviation, name, conversionToSI, conversionFromSI);
        }

        public static TemperatureUnit SIBaseUnit => Kelvin;
        public static Dimensions Dimensions { get; } = new(temperature: 1);

        /// <summary>
        /// The Kelvin (K) is the base unit of temperature in the International System of Units (SI). A zero on the Kelvin scale is equal to absolute zero. A temperature difference of one in the Kelvin scale is equal to a temperature difference of one in the Celsius scale.
        /// </summary>
        public static TemperatureUnit Kelvin { get; } = new TemperatureUnit("K", "Kelvin", 1, true);

        /// <summary>
        ///     The degree Celsius (°C) is a temperature scale on which the freezing point of water is at 0°, and the boiling point
        ///     is at 100°. The Celsius scale is the most widely used temperature scale in the world.
        /// </summary>
        public static TemperatureUnit DegreesCelsius { get; } = new("°C", "degree Celsius", c => c + 273.15, k => k - 273.15);

        /// <summary>
        ///     The degree Fahrenheit (°F) is a temperature scale on which the freezing point of water is at 32°, and the boiling
        ///     point is at 212°.
        /// </summary>
        public static TemperatureUnit DegreesFahrenheit { get; } = new("°F", "degree Fahrenheit", f => ((f - 32) * 5d / 9d) + 273.15, k => ((k - 273.15) * 1.8d) + 32);

        /// <summary>
        ///     The degree Rankine (°R) is a temperature scale on which the freezing point of water is at 491.67°, and the boiling
        ///     point is at 671.67°. Similar to the Kelvin scale, zero on the Rankine scale is absolute zero, but a temperature
        ///     difference of one Rankine degree is defined as equal to one Fahrenheit degree.
        /// </summary>
        [UnitAlias("°Ra")]
        public static TemperatureUnit DegreesRankine { get; } = new("°R", "degree Rankine", r => r * 5 / 9d, k => k * 9 / 5d);

        /// <summary>
        ///     The degree Rømer (°Rø) is a temperature scale on which the freezing point of water is at 7.5°, and the boiling
        ///     point is at 60°.
        /// </summary>
        public static TemperatureUnit DegreesRømer { get; } = new("°Rø", "degree Rømer", ro => ((ro - 7.5) * (40 / 21d)) + 273.15, k => ((k - 273.15) * 21 / 40d) + 7.5);

        /// <summary>
        ///     The degree Réaumur (°Ré) is a temperature scale on which the freezing point of water is at 0°, and the boiling
        ///     point is at 80°.
        /// </summary>
        public static TemperatureUnit DegreesRéaumur { get; } = new("°Ré", "degree Réamur", re => (re * (5 / 4d)) + 273.15, k => (k - 273.15) * (4 / 5d));

        /// <summary>
        ///     The degree Delisle (°D) is a temperature scale on which the boiling point of water is at 0°, and the freezing point
        ///     is at 150°. Unlike most other temperature scales, higher measurements in degrees Delisle are colder, while lower
        ///     measurements are warmer.
        /// </summary>
        public static TemperatureUnit DegreesDelisle { get; } = new("°D", "degree Delisle", d => 373.15 - (d * (2 / 3d)), k => (373.15 - k) * (3 / 2d));

        /// <summary>
        ///     The degree Newton (°N) is a temperature scale on which the freezing point of water is at 0°, and the boiling point
        ///     is at 33°.
        /// </summary>
        public static TemperatureUnit DegreesNewton { get; } = new("°N", "degree Newton", n => (n * 100 / 33d) + 273.15, k => (k - 273.15) * 33d / 100d);

        public sealed class CompositeUnitBuilder<TUnitIn, TCompositeUnit> :
            PrefixedCompositeUnitBuilder<TemperatureUnit, IPrefixableTemperatureUnits<TCompositeUnit>>,
            IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, IPrefixableTemperatureUnits<TCompositeUnit>>,
            ICompositeUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, TUnitIn, TemperatureUnit>,
            IPrefixableTemperatureUnits<TCompositeUnit>
            where TCompositeUnit : ICompositeUnit<TUnitIn, TemperatureUnit>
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

            public TCompositeUnit Kelvin => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, TemperatureUnit.Kelvin.GetPrefixedUnit(_prefix));

            public static CompositeUnitBuilder<TUnitIn, TCompositeUnit> Create(TUnitIn precedingUnit)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(precedingUnit);
            }

            static IPrefixableTemperatureUnits<TCompositeUnit> IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, IPrefixableTemperatureUnits<TCompositeUnit>>.Create(
                MetricUnitPrefix prefix)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(prefix);
            }

            public override IPrefixableTemperatureUnits<TCompositeUnit> Create(MetricUnitPrefix prefix)
            {
                _prefix = prefix;
                return this;
            }

            public static implicit operator CompositeUnitBuilder<TUnitIn, TCompositeUnit>(TUnitIn unit)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(unit);
            }
        }

        public interface IPrefixableTemperatureUnits<out TCompositeUnit>
        {
            TCompositeUnit Kelvin { get; }
        }

    }
}
