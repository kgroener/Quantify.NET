using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using System;
using System.Numerics;
using Quantify.NET.Numerics;
using Quantify.NET.Values;

namespace Quantify.NET.Quantities.Units.Base.Composition
{
    /// <summary>
    /// Represents a unit that can be prefixed.
    /// </summary>
    /// <typeparam name="TUnit"></typeparam>
    /// <typeparam name="TPrefixBuilder"></typeparam>
    /// <typeparam name="TPrefixableUnits"></typeparam>
    public abstract record PrefixableUnit<TUnit, TPrefixBuilder, TPrefixableUnits> : Unit<TUnit>, IPrefixBuilder<TPrefixBuilder, TPrefixableUnits>
        where TUnit : PrefixableUnit<TUnit, TPrefixBuilder, TPrefixableUnits>, IUnitMetadata<TUnit>
        where TPrefixBuilder : IPrefixedUnitBuilder<TPrefixBuilder, TPrefixableUnits>, TPrefixableUnits
    {
        /// <summary>
        /// Creates a new instance of the <see cref="PrefixableUnit{TUnit, TPrefixBuilder, TPrefixableUnits}"/> class.
        /// </summary>
        /// <param name="abbreviation"></param>
        /// <param name="name"></param>
        /// <param name="factorToBase"></param>
        /// <param name="isPrefixAllowed"></param>
        /// <param name="source"></param>
        /// <param name="prefixPower"></param>
        protected PrefixableUnit(string abbreviation, string name, Rational128 factorToBase, bool isPrefixAllowed, TUnit? source = default, int prefixPower = 0) : base(abbreviation, name, factorToBase, isPrefixAllowed, source, prefixPower)
        {
        }

        /// <summary>
        /// Creates a new instance of the <see cref="PrefixableUnit{TUnit, TPrefixBuilder, TPrefixableUnits}"/> class.
        /// </summary>
        /// <param name="abbreviation"></param>
        /// <param name="name"></param>
        /// <param name="factorToBase"></param>
        /// <param name="offsetToBase"></param>
        /// <param name="isPrefixAllowed"></param>
        /// <param name="source"></param>
        /// <param name="prefixPower"></param>
        protected PrefixableUnit(string abbreviation, string name, Rational128 factorToBase, Rational128 offsetToBase, bool isPrefixAllowed, TUnit? source = default, int prefixPower = 0) : base(abbreviation, name, factorToBase, offsetToBase, isPrefixAllowed, source, prefixPower)
        {
        }

        /// <summary>
        /// Creates a new instance of the <see cref="PrefixableUnit{TUnit, TPrefixBuilder, TPrefixableUnits}"/> class.
        /// </summary>
        /// <param name="abbreviation"></param>
        /// <param name="name"></param>
        /// <param name="conversionToSI"></param>
        /// <param name="conversionFromSI"></param>
        protected PrefixableUnit(string abbreviation, string name, Func<Rational128, Rational128> conversionToSI, Func<Rational128, Rational128> conversionFromSI) : base(abbreviation, name, conversionToSI, conversionFromSI)
        {
        }

        /// <inheritdoc />
        public static TPrefixableUnits Quetta { get; } = TPrefixBuilder.Create(MetricUnitPrefix.Quetta);

        /// <inheritdoc />
        public static TPrefixableUnits Ronna { get; } = TPrefixBuilder.Create(MetricUnitPrefix.Ronna);

        /// <inheritdoc />
        public static TPrefixableUnits Yotta { get; } = TPrefixBuilder.Create(MetricUnitPrefix.Yotta);

        /// <inheritdoc />
        public static TPrefixableUnits Zetta { get; } = TPrefixBuilder.Create(MetricUnitPrefix.Zetta);

        /// <inheritdoc />
        public static TPrefixableUnits Exa { get; } = TPrefixBuilder.Create(MetricUnitPrefix.Exa);

        /// <inheritdoc />
        public static TPrefixableUnits Peta { get; } = TPrefixBuilder.Create(MetricUnitPrefix.Peta);

        /// <inheritdoc />
        public static TPrefixableUnits Tera { get; } = TPrefixBuilder.Create(MetricUnitPrefix.Tera);

        /// <inheritdoc />
        public static TPrefixableUnits Giga { get; } = TPrefixBuilder.Create(MetricUnitPrefix.Giga);

        /// <inheritdoc />
        public static TPrefixableUnits Mega { get; } = TPrefixBuilder.Create(MetricUnitPrefix.Mega);

        /// <inheritdoc />
        public static TPrefixableUnits Kilo { get; } = TPrefixBuilder.Create(MetricUnitPrefix.Kilo);

        /// <inheritdoc />
        public static TPrefixableUnits Hecto { get; } = TPrefixBuilder.Create(MetricUnitPrefix.Hecto);

        /// <inheritdoc />
        public static TPrefixableUnits Deca { get; } = TPrefixBuilder.Create(MetricUnitPrefix.Deca);

        /// <inheritdoc />
        public static TPrefixableUnits Deci { get; } = TPrefixBuilder.Create(MetricUnitPrefix.Deci);

        /// <inheritdoc />
        public static TPrefixableUnits Centi { get; } = TPrefixBuilder.Create(MetricUnitPrefix.Centi);

        /// <inheritdoc />
        public static TPrefixableUnits Milli { get; } = TPrefixBuilder.Create(MetricUnitPrefix.Milli);

        /// <inheritdoc />
        public static TPrefixableUnits Micro { get; } = TPrefixBuilder.Create(MetricUnitPrefix.Micro);

        /// <inheritdoc />
        public static TPrefixableUnits Nano { get; } = TPrefixBuilder.Create(MetricUnitPrefix.Nano);

        /// <inheritdoc />
        public static TPrefixableUnits Pico { get; } = TPrefixBuilder.Create(MetricUnitPrefix.Pico);

        /// <inheritdoc />
        public static TPrefixableUnits Femto { get; } = TPrefixBuilder.Create(MetricUnitPrefix.Femto);

        /// <inheritdoc />
        public static TPrefixableUnits Atto { get; } = TPrefixBuilder.Create(MetricUnitPrefix.Atto);

        /// <inheritdoc />
        public static TPrefixableUnits Zepto { get; } = TPrefixBuilder.Create(MetricUnitPrefix.Zepto);

        /// <inheritdoc />
        public static TPrefixableUnits Yocto { get; } = TPrefixBuilder.Create(MetricUnitPrefix.Yocto);

        /// <inheritdoc />
        public static TPrefixableUnits Ronto { get; } = TPrefixBuilder.Create(MetricUnitPrefix.Ronto);

        /// <inheritdoc />
        public static TPrefixableUnits Quecto { get; } = TPrefixBuilder.Create(MetricUnitPrefix.Quecto);
    }
}
