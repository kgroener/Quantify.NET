using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Numerics;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Contracts;
using System;
using System.Diagnostics.CodeAnalysis;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Represents a unit of ratio, which is a dimensionless quantity that expresses the relative size of two quantities.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record RatioUnit
    {
        /// <summary>
        /// Per unit is the standard unit of ratio, representing a ratio per one (x:1).
        /// </summary>
        [UnitAlias("pu", "per unit")]
        public static RatioUnit PerUnit { get; } = new RatioUnit("", "per unit", new Rational128(1, 1));
        /// <summary>
        /// To one is a unit of ratio that represents a ratio of (x:1).
        /// </summary>
        public static RatioUnit ToOne { get; } = new RatioUnit(":1", "to 1", new Rational128(1, 1), omitValueSeparator: true);
        /// <summary>
        /// Percent is a unit of ratio that represents a ratio per one hundred (x:100).
        /// </summary>
        public static RatioUnit Percent { get; } = new RatioUnit("%", "percent", new Rational128(1, 100));
        /// <summary>
        /// Per mille is a unit of ratio that represents a ratio per one thousand (x:1000).
        /// </summary>
        public static RatioUnit PerMille { get; } = new RatioUnit("‰", "per mille", new Rational128(1, 1000));
        /// <summary>
        /// Permyriad is a unit of ratio that represents a ratio per ten thousand (x:10000).
        /// </summary>
        public static RatioUnit Permyriad { get; } = new RatioUnit("‱", "permyriad", new Rational128(1, 10000));
        /// <summary>
        /// Parts per million is a unit of ratio that represents a ratio per one million (x:1000000).
        /// </summary>
        public static RatioUnit PartsPerMillion { get; } = new RatioUnit("ppm", "parts per million", new Rational128(1, 1000000));
        /// <summary>
        /// Parts per billion is a unit of ratio that represents a ratio per one billion (x:1000000000).
        /// </summary>
        public static RatioUnit PartsPerBillion { get; } = new RatioUnit("ppb", "parts per billion", new Rational128(1, 1000000000));

        /// <summary>
        /// Parts per trillion is a unit of ratio that represents a ratio per one trillion (x:1000000000000).
        /// </summary>
        public static RatioUnit PartsPerTrillion { get; } = new RatioUnit("ppt", "parts per trillion", new Rational128(1, 1000000000000));

        /// <summary>
        /// The SI base unit of ratio is to one (x:1).
        /// </summary>
        public static RatioUnit SIBaseUnit { get; } = ToOne;

        /// <summary>
        /// The base unit of ratio is to one (x:1).
        /// </summary>
        public static RatioUnit BaseUnit { get; } = SIBaseUnit;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new Dimensions(other: 0);

        /// <summary>
        /// Creates a new instance of <see cref="RatioUnit"/> with the specified abbreviation, name, factor to base unit, and whether to omit the value separator.
        /// </summary>
        /// <param name="abbreviation"></param>
        /// <param name="name"></param>
        /// <param name="factorToBase"></param>
        /// <param name="omitValueSeparator"></param>
        public RatioUnit(string abbreviation, string name, Rational128 factorToBase, bool omitValueSeparator = false) : base(abbreviation, name, factorToBase, false)
        {
            OmitValueSeparator = omitValueSeparator;
        }

        /// <summary>
        /// Creates a new instance of <see cref="RatioUnit"/> representing the ratio of two units.
        /// </summary>
        /// <typeparam name="TUnit"></typeparam>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns></returns>
        public static RatioUnit CreateFrom<TUnit>(TUnit a, TUnit b)
            where TUnit : class, IUnit<TUnit>, IUnitMetadata<TUnit>
        {
            return GetOrAddComposite(a, b, (x, y) => Create(x, y));
        }

        private static RatioUnit Create<TUnit>(TUnit a, TUnit b)
            where TUnit : class, IUnit<TUnit>, IUnitMetadata<TUnit>
        {
            string aAbbreviation = a.Abbreviation;
            string bAbbreviation = b.Abbreviation;
            if (a.IsComposite)
            {
                aAbbreviation = $"({a.Abbreviation})";
            }

            if (b.IsComposite)
            {
                bAbbreviation = $"({b.Abbreviation})";
            }

            return UnitName.Of(a).Per(b).Build(unitName => new RatioUnit(
                    $"{aAbbreviation}/{bAbbreviation}",
                    unitName,
                    a.FactorToBase / b.FactorToBase,
                    false));
        }

        /// <inheritdoc cref="Unit{TUnit}.Parse(string, IFormatProvider?)" />
        public static new RatioUnit Parse(string s, IFormatProvider? provider = null)
        {
            if (s == string.Empty)
            {
                return BaseUnit;
            }

            return Unit<RatioUnit>.Parse(s, provider);
        }

        /// <inheritdoc cref="Unit{TUnit}.Parse(ReadOnlySpan{char}, IFormatProvider?)" />
        public static new RatioUnit Parse(ReadOnlySpan<char> s, IFormatProvider? provider = null)
        {
            if (s.IsEmpty)
            {
                return BaseUnit;
            }
            return Unit<RatioUnit>.Parse(s, provider);
        }

        /// <inheritdoc cref="Unit{TUnit}.TryParse(string?, IFormatProvider?, out TUnit)" />
        public static new bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, [MaybeNullWhen(false)] out RatioUnit unit)
        {
            if (s == string.Empty)
            {
                unit = BaseUnit;
                return true;
            }

            return Unit<RatioUnit>.TryParse(s, provider, out unit);
        }

        /// <inheritdoc cref="Unit{TUnit}.TryParse(ReadOnlySpan{char}, IFormatProvider?, out TUnit)" />
        public static new bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, [MaybeNullWhen(false)] out RatioUnit unit)
        {
            if (s.IsEmpty)
            {
                unit = BaseUnit;
                return true;
            }
            return Unit<RatioUnit>.TryParse(s, provider, out unit);
        }
    }
}
