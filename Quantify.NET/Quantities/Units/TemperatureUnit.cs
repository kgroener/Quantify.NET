using Quantify.NET.Contracts;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Quantify.NET.Quantities.Units.TemperatureUnit;

namespace Quantify.NET.Quantities.Units
{
    public sealed record TemperatureUnit : PrefixableUnit<TemperatureUnit, Temperature, CompositeUnitBuilder<None, TemperatureUnit>, IPrefixableTemperatureUnits<None, TemperatureUnit>>,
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

        public static TemperatureUnit BaseUnit => Kelvin;

        /// <summary>
        /// The Kelvin (K) is the base unit of temperature in the International System of Units (SI). A zero on the Kelvin scale is equal to absolute zero. A temperature difference of one in the Kelvin scale is equal to a temperature difference of one in the Celsius scale.
        /// </summary>
        public static TemperatureUnit Kelvin { get; } = new TemperatureUnit("K", "Kelvin", 1, true);

        /// <summary>
        /// The degree Celsius (°C) is a temperature scale on which the freezing point of water is at 0°, and the boiling point is at 100°. The Celsius scale is the most widely used temperature scale in the world.
        /// </summary>
        public static TemperatureUnit DegreesCelsius { get; } = new TemperatureUnit("°C", "degrees Celsius", (c) => c - 273.15, (k) => k + 273.15);

        /// <summary>
        /// The degree Fahrenheit (°F) is a temperature scale on which the freezing point of water is at 32°, and the boiling point is at 212°.
        /// </summary>
        public static TemperatureUnit DegreesFahrenheit { get; } = new TemperatureUnit("°F", "degrees Fahrenheit", (f) => (f * 9 / 5d) - 459.67, (k) => (k + 459.67) * 5 / 9d);

        /// <summary>
        /// The degree Rankine (°R) is a temperature scale on which the freezing point of water is at 491.67°, and the boiling point is at 671.67°. Similar to the Kelvin scale, zero on the Rankine scale is absolute zero, but a temperature difference of one Rankine degree is defined as equal to one Fahrenheit degree.
        /// </summary>
        public static TemperatureUnit DegreesRankine { get; } = new TemperatureUnit("°R", "degrees Rankine", (r) => r - 459.67, (k) => k + 459.67);

        /// <summary>
        /// The degree Rømer (°Rø) is a temperature scale on which the freezing point of water is at 7.5°, and the boiling point is at 60°.
        /// </summary>
        public static TemperatureUnit DegreesRømer { get; } = new TemperatureUnit("°Rø", "degrees Rømer", (ro) => ((ro - 273.15) * 21 / 40d) + 7.5, (k) => ((k - 7.5) * (40 / 21d)) + 273.15);

        /// <summary>
        /// The degree Réaumur (°Ré) is a temperature scale on which the freezing point of water is at 0°, and the boiling point is at 80°. 
        /// </summary>
        public static TemperatureUnit DegreesRéaumur { get; } = new TemperatureUnit("°Ré", "degrees Réamur", (re) => (re - 273.15) * (4 / 5d), (k) => (k * (5 / 4d)) + 273.15);

        /// <summary>
        /// The degree Delisle (°D) is a temperature scale on which the boiling point of water is at 0°, and the freezing point is at 150°. Unlike most other temperature scales, higher measurements in degrees Delisle are colder, while lower measurements are warmer.
        /// </summary>
        public static TemperatureUnit DegreesDelisle { get; } = new TemperatureUnit("°D", "degrees Delisle", (d) => (373.15 - d) * (3/2d), (k) => 373.15 - (k * (2/3d)));

        public sealed class CompositeUnitBuilder<TUnitIn, TCompositeUnit> :
            PrefixedCompositeUnitBuilder<TUnitIn, TemperatureUnit, TCompositeUnit, IPrefixableTemperatureUnits<TUnitIn, TCompositeUnit>>,
            IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, IPrefixableTemperatureUnits<TUnitIn, TCompositeUnit>>,
            ICompositeUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, TUnitIn, TemperatureUnit>,
            IPrefixableTemperatureUnits<TUnitIn, TCompositeUnit>
            where TCompositeUnit : ICompositeUnit<TCompositeUnit, TUnitIn, TemperatureUnit>
            where TUnitIn : IUnitMetadata<TUnitIn>
        {
            private readonly TUnitIn _precedingUnit;
            private UnitPrefix _prefix = UnitPrefix.None;

            private CompositeUnitBuilder(TUnitIn precedingUnit)
            {
                _precedingUnit = precedingUnit;
            }

            private CompositeUnitBuilder(UnitPrefix prefix)
            {
                if (typeof(TUnitIn) != typeof(None))
                {
                    throw new InvalidOperationException("Expected a None unit as preceding unit.");
                }

                _prefix = prefix;
            }

            public TCompositeUnit Kelvin => TCompositeUnit.Create(_precedingUnit, TemperatureUnit.Kelvin.GetPrefixedUnit(_prefix));

            public static CompositeUnitBuilder<TUnitIn, TCompositeUnit> Create(TUnitIn precedingUnit)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(precedingUnit);
            }

            static IPrefixableTemperatureUnits<TUnitIn, TCompositeUnit> IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, IPrefixableTemperatureUnits<TUnitIn, TCompositeUnit>>.Create(
                UnitPrefix prefix)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(prefix);
            }

            public override IPrefixableTemperatureUnits<TUnitIn, TCompositeUnit> Create(UnitPrefix prefix)
            {
                _prefix = prefix;
                return this;
            }
        }

        public interface IPrefixableTemperatureUnits<TUnitIn, out TCompositeUnit>
            where TCompositeUnit : ICompositeUnit<TCompositeUnit, TUnitIn, TemperatureUnit>
            where TUnitIn : IUnitMetadata<TUnitIn>
        {
            TCompositeUnit Kelvin { get; }
        }

    }
}
