using System.Text;
using Microsoft.CodeAnalysis.CSharp;
using Quantify.NET.SourceGenerator.Models;

namespace Quantify.NET.SourceGenerator.Source
{
    internal class Sources
    {
        private const string QuantitySource = @"
#nullable enable

using Quantify.NET.Extensions;
using System;
using System.Numerics;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Quantities.Units.Base.Contracts;
using Quantify.NET.Quantities.Base.Contracts;

namespace #{NAMESPACE}#
{
    public readonly partial struct #{QUANTITY_DECLARATION}#
    {
        /// <summary>
        /// Creates a default instance of #{QUANTITY_NAME}#.
        /// </summary>
        [SetsRequiredMembers]
        public #{QUANTITY_NAME}#()
        {
            Value = default;
            Unit = #{QUANTITY_UNIT}#.SIBaseUnit;
        }

        /// <summary>
        /// Creates a new instance of #{QUANTITY_NAME}# with the given value and unit.
        /// </summary>
        [SetsRequiredMembers]
        public #{QUANTITY_NAME}#(#{QUANTITY_VALUE}# value, #{QUANTITY_UNIT}# unit)
        {
            Value = value;
            Unit = unit;
        }

        /// <inheritdoc />
        public required #{QUANTITY_VALUE}# Value { get; init; }

        /// <inheritdoc />
        public required #{QUANTITY_UNIT}# Unit { get; init; }

        /// <inheritdoc />
        string IQuantity<#{QUANTITY_VALUE}#>.Unit => Unit.Abbreviation;

        #{QUANTITY_VALUE}# IQuantityWithUnit<#{QUANTITY_VALUE}#>.Value => Value;
        /// <inheritdoc />
        IUnit IQuantityWithUnit<#{QUANTITY_VALUE}#>.Unit => Unit;

        /// <inheritdoc />
        public static #{QUANTITY_TYPE}# Of(#{QUANTITY_VALUE}# value, #{QUANTITY_UNIT}# unit)
        {
            return new #{QUANTITY_TYPE}#(value, unit);
        }

        /// <inheritdoc />
        public IQuantity<#{QUANTITY_VALUE}#> ConvertTo(IUnit unit)
        {
            return ConvertTo((#{QUANTITY_UNIT}#)unit);
        }

        /// <inheritdoc />
        public #{QUANTITY_TYPE}# ConvertTo(#{QUANTITY_UNIT}# unit)
        {
            return Of(Unit.Convert(Value, unit), unit);
        }

        /// <inheritdoc />
        public #{QUANTITY_TYPE}# ConvertToBaseUnit()
        {
            return Of(Unit.Convert(Value, #{QUANTITY_UNIT}#.BaseUnit), #{QUANTITY_UNIT}#.BaseUnit);
        }

        /// <inheritdoc />
        public #{QUANTITY_TYPE}# ConvertToSIUnit()
        {
            return Of(Unit.Convert(Value, #{QUANTITY_UNIT}#.SIBaseUnit), #{QUANTITY_UNIT}#.SIBaseUnit);
        }

        /// <summary>
        /// Casts this #{QUANTITY_NAME}# to a <see cref=""#{QUANTITY_NAME}#{TOther}""/>
        /// </summary>
        /// <typeparam name=""TOther""></typeparam>
        /// <returns></returns>
        public #{QUANTITY_OTHER_TYPE}# Cast<TOther>()
            where TOther : struct, IFloatingPoint<TOther>, IPowerFunctions<TOther>
        {
            return #{QUANTITY_OTHER_TYPE}#.Of(TOther.CreateChecked(Value), Unit);
        }

        /// <inheritdoc />
        public int CompareTo(#{QUANTITY_TYPE}# other)
        {
            if (Unit is null && other.Unit is null)
            {
                return Value.CompareTo(other.Value);
            }

            if (Unit is null)
            {
                return -1;
            }

            if (other.Unit is null)
            {
                return 1;
            }

            var converted = other.ConvertTo(Unit);

            bool isAlmostEqual = Value.IsEqualWithinTolerance(converted.Value);
            return isAlmostEqual ? 0 : Value.CompareTo(converted.Value);
        }

        /// <inheritdoc />
        public bool IsSameAs(#{QUANTITY_TYPE}# other)
        {
            if (Unit is null || other.Unit is null)
            {
                return Unit is null && other.Unit is null && Value.IsEqualWithinTolerance(other.Value);
            }

            return this.IsSameAs<#{QUANTITY_TYPE}#, #{QUANTITY_VALUE}#, #{QUANTITY_UNIT}#, #{QUANTITY_DELTA}#, #{QUANTITY_DELTA_UNIT}#>(other);
        }

        /// <inheritdoc />
        public bool Equals(#{QUANTITY_TYPE}# other)
        {
            if (Unit is null || other.Unit is null)
            {
                return Unit is null && other.Unit is null && Value.IsEqualWithinTolerance(other.Value);
            }

            return Value.IsEqualWithinTolerance(other.Value) && Unit.Equals(other.Unit);
        }

        /// <inheritdoc />
        public override bool Equals(object? obj)
        {
            if (obj is #{QUANTITY_TYPE}# q)
            {
                return Equals(q);
            }

            return false;
        }

        /// <inheritdoc />
        public override int GetHashCode()
        {
            return HashCode.Combine(Value, Unit);
        }

        /// <inheritdoc />
        public override string ToString()
        {
            return this.ToString<#{QUANTITY_TYPE}#, #{QUANTITY_VALUE}#, #{QUANTITY_UNIT}#, #{QUANTITY_DELTA}#, #{QUANTITY_DELTA_UNIT}#>(null, null);
        }

        /// <inheritdoc />
        public string ToString(string? format)
        {
            return this.ToString<#{QUANTITY_TYPE}#, #{QUANTITY_VALUE}#, #{QUANTITY_UNIT}#, #{QUANTITY_DELTA}#, #{QUANTITY_DELTA_UNIT}#>(format, null);
        }

        /// <inheritdoc />
        public string ToString(CultureInfo culture)
        {
            return this.ToString<#{QUANTITY_TYPE}#, #{QUANTITY_VALUE}#, #{QUANTITY_UNIT}#, #{QUANTITY_DELTA}#, #{QUANTITY_DELTA_UNIT}#>(null, culture);
        }

        /// <inheritdoc />
        public string ToString(string? format, CultureInfo culture)
        {
            return this.ToString<#{QUANTITY_TYPE}#, #{QUANTITY_VALUE}#, #{QUANTITY_UNIT}#, #{QUANTITY_DELTA}#, #{QUANTITY_DELTA_UNIT}#>(format, culture);
        }

        /// <inheritdoc />
        public string ToString(string? format, IFormatProvider? formatProvider)
        {
            return this.ToString<#{QUANTITY_TYPE}#, #{QUANTITY_VALUE}#, #{QUANTITY_UNIT}#, #{QUANTITY_DELTA}#, #{QUANTITY_DELTA_UNIT}#>(format, formatProvider);
        }

        /// <inheritdoc />
        public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        {
            return this.TryFormat<#{QUANTITY_TYPE}#, #{QUANTITY_VALUE}#, #{QUANTITY_UNIT}#, #{QUANTITY_DELTA}#, #{QUANTITY_DELTA_UNIT}#>(destination, out charsWritten, format, provider);
        }

        /// <inheritdoc />
        public static IQuantity<TOther> Create<TOther>(TOther value, IUnit unit) where TOther : struct, IFloatingPoint<TOther>, IPowerFunctions<TOther>
        {
            return new #{QUANTITY_OTHER_TYPE}#(value, (#{QUANTITY_UNIT}#)unit);
        }

        /// <inheritdoc />
        public static IEnumerable<IUnit> EnumerateUnits()
        {
            return #{QUANTITY_UNIT}#.EnumerateUnits();
        }

        /// <inheritdoc />
        public static #{QUANTITY_TYPE}# Parse(string s)
        {
            return QuantityHelper.Parse<#{QUANTITY_TYPE}#, #{QUANTITY_VALUE}#, #{QUANTITY_UNIT}#, #{QUANTITY_DELTA}#, #{QUANTITY_DELTA_UNIT}#>(s, null);
        }

        /// <inheritdoc />
        public static #{QUANTITY_TYPE}# Parse(string s, CultureInfo culture)
        {
            return QuantityHelper.Parse<#{QUANTITY_TYPE}#, #{QUANTITY_VALUE}#, #{QUANTITY_UNIT}#, #{QUANTITY_DELTA}#, #{QUANTITY_DELTA_UNIT}#>(s, culture);
        }

        /// <inheritdoc />
        public static #{QUANTITY_TYPE}# Parse(string s, IFormatProvider? provider)
        {
            return QuantityHelper.Parse<#{QUANTITY_TYPE}#, #{QUANTITY_VALUE}#, #{QUANTITY_UNIT}#, #{QUANTITY_DELTA}#, #{QUANTITY_DELTA_UNIT}#>(s, provider);
        }

        /// <inheritdoc />
        public static #{QUANTITY_TYPE}# Parse(ReadOnlySpan<char> s, IFormatProvider? provider)
        {
            return QuantityHelper.Parse<#{QUANTITY_TYPE}#, #{QUANTITY_VALUE}#, #{QUANTITY_UNIT}#, #{QUANTITY_DELTA}#, #{QUANTITY_DELTA_UNIT}#>(s, provider);
        }

        /// <summary>
        /// Parses a character span using the current culture.
        /// </summary>
        public static #{QUANTITY_TYPE}# Parse(ReadOnlySpan<char> s)
        {
            return Parse(s, (IFormatProvider?)null);
        }

        /// <summary>
        /// Parses a character span using the specified culture.
        /// </summary>
        public static #{QUANTITY_TYPE}# Parse(ReadOnlySpan<char> s, CultureInfo culture)
        {
            return Parse(s, (IFormatProvider)culture);
        }

        /// <inheritdoc />
        public static bool TryParse([NotNullWhen(true)] string? s, [MaybeNullWhen(false)] out #{QUANTITY_TYPE}# result)
        {
            return QuantityHelper.TryParse<#{QUANTITY_TYPE}#, #{QUANTITY_VALUE}#, #{QUANTITY_UNIT}#, #{QUANTITY_DELTA}#, #{QUANTITY_DELTA_UNIT}#>(s, null, out result);
        }

        /// <inheritdoc />
        public static bool TryParse([NotNullWhen(true)] string? s, CultureInfo culture, [MaybeNullWhen(false)] out #{QUANTITY_TYPE}# result)
        {
            return QuantityHelper.TryParse<#{QUANTITY_TYPE}#, #{QUANTITY_VALUE}#, #{QUANTITY_UNIT}#, #{QUANTITY_DELTA}#, #{QUANTITY_DELTA_UNIT}#>(s, culture, out result);
        }

        /// <inheritdoc />
        public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, [MaybeNullWhen(false)] out #{QUANTITY_TYPE}# result)
        {
            return QuantityHelper.TryParse<#{QUANTITY_TYPE}#, #{QUANTITY_VALUE}#, #{QUANTITY_UNIT}#, #{QUANTITY_DELTA}#, #{QUANTITY_DELTA_UNIT}#>(s, provider, out result);
        }

        /// <inheritdoc />
        public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, [MaybeNullWhen(false)] out #{QUANTITY_TYPE}# result)
        {
            return QuantityHelper.TryParse<#{QUANTITY_TYPE}#, #{QUANTITY_VALUE}#, #{QUANTITY_UNIT}#, #{QUANTITY_DELTA}#, #{QUANTITY_DELTA_UNIT}#>(s, provider, out result);
        }

        /// <summary>
        /// Tries to parse a character span using the current culture.
        /// </summary>
        public static bool TryParse(ReadOnlySpan<char> s, [MaybeNullWhen(false)] out #{QUANTITY_TYPE}# result)
        {
            return TryParse(s, (IFormatProvider?)null, out result);
        }

        /// <summary>
        /// Tries to parse a character span using the specified culture.
        /// </summary>
        public static bool TryParse(ReadOnlySpan<char> s, CultureInfo culture, [MaybeNullWhen(false)] out #{QUANTITY_TYPE}# result)
        {
            return TryParse(s, (IFormatProvider)culture, out result);
        }

        /// <inheritdoc />
        public static bool operator ==(#{QUANTITY_TYPE}# left, #{QUANTITY_TYPE}# right)
        {
            return left.IsSameAs(right);
        }

        /// <inheritdoc />
        public static bool operator !=(#{QUANTITY_TYPE}# left, #{QUANTITY_TYPE}# right)
        {
            return !left.IsSameAs(right);
        }

        /// <inheritdoc />
        public static bool operator <(#{QUANTITY_TYPE}# left, #{QUANTITY_TYPE}# right)
        {
            return left.CompareTo(right) < 0;
        }

        /// <inheritdoc />
        public static bool operator >(#{QUANTITY_TYPE}# left, #{QUANTITY_TYPE}# right)
        {
            return left.CompareTo(right) > 0;
        }

        /// <inheritdoc />
        public static bool operator <=(#{QUANTITY_TYPE}# left, #{QUANTITY_TYPE}# right)
        {
            return left.CompareTo(right) <= 0;
        }

        /// <inheritdoc />
        public static bool operator >=(#{QUANTITY_TYPE}# left, #{QUANTITY_TYPE}# right)
        {
            return left.CompareTo(right) >= 0;
        }

        /// <inheritdoc />
        public static #{QUANTITY_TYPE}# operator *(#{QUANTITY_TYPE}# left, #{QUANTITY_VALUE}# right)
        {
            return new #{QUANTITY_TYPE}#(left.Value * right, left.Unit);
        }

        /// <inheritdoc />
        public static #{QUANTITY_TYPE}# operator /(#{QUANTITY_TYPE}# left, #{QUANTITY_VALUE}# right)
        {
            return new #{QUANTITY_TYPE}#(left.Value / right, left.Unit);
        }

        /// <inheritdoc />
        public static global::Quantify.NET.Quantities.Ratio<#{QUANTITY_VALUE}#> operator /(#{QUANTITY_TYPE}# left, #{QUANTITY_TYPE}# right)
        {
            return new global::Quantify.NET.Quantities.Ratio<#{QUANTITY_VALUE}#>(left.Value / right.Value, global::Quantify.NET.Quantities.Units.RatioUnit.CreateFrom(left.Unit, right.Unit));
        }

        #{RATIO_OPERATORS}#

        /// <inheritdoc />
        public static #{QUANTITY_TYPE}# operator +(#{QUANTITY_TYPE}# left, #{QUANTITY_DELTA}# right)
        {
            var delta = right.ConvertTo(#{QUANTITY_LEFT_DELTA_UNIT}#);

            return new #{QUANTITY_TYPE}#(left.Value + delta.Value, left.Unit);
        }

        /// <inheritdoc />
        public static #{QUANTITY_TYPE}# operator -(#{QUANTITY_TYPE}# left, #{QUANTITY_DELTA}# right)
        {
            var delta = right.ConvertTo(#{QUANTITY_LEFT_DELTA_UNIT}#);

            return new #{QUANTITY_TYPE}#(left.Value - delta.Value, left.Unit);
        }

        /// <inheritdoc />
        public static #{QUANTITY_TYPE}# operator +(#{QUANTITY_TYPE}# left, #{QUANTITY_VALUE}# right)
        {
            return new #{QUANTITY_TYPE}#(left.Value + right, left.Unit);
        }

        /// <inheritdoc />
        public static #{QUANTITY_TYPE}# operator -(#{QUANTITY_TYPE}# left, #{QUANTITY_VALUE}# right)
        {
            return new #{QUANTITY_TYPE}#(left.Value - right, left.Unit);
        }

        /// <inheritdoc />
        public static explicit operator #{QUANTITY_VALUE}#(#{QUANTITY_TYPE}# self)
        {
            return self.Value;
        }

        /// <inheritdoc />
        public static bool TryParseUnit(string s, IFormatProvider? provider, out IUnit? unit)
        {
            if(#{QUANTITY_UNIT}#.TryParse(s, provider, out var u))
            {
                unit = u;
                return true;
            }

            unit = null;
            return false;
        }

        /// <inheritdoc />
        public static bool TryParse<TOther>(string s, IFormatProvider? provider, out IQuantity<TOther>? quantity) where TOther : struct, IFloatingPoint<TOther>, IPowerFunctions<TOther>
        {
            if(#{QUANTITY_OTHER_TYPE}#.TryParse(s, provider, out var q))
            {
                quantity = q;
                return true;
            }

            quantity = null;
            return false;
        }

        #{GENERIC_QUANTITY_METHODS}#
    }
}
";

        private const string UnitSource = @"
#nullable enable

using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Contracts;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Quantities.Base;
using Quantify.NET.Numerics;
using Quantify.NET.Parsing;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using static #{NAMESPACE}#.#{UNIT_NAME}#;

namespace #{NAMESPACE}#
{
    public partial record #{UNIT_NAME}# : 
        PrefixableUnit<#{UNIT_NAME}#, CompositeUnitBuilder, IPrefixable#{UNIT_NAME}#s<#{UNIT_NAME}#>>, 
        IUnitMetadata<#{UNIT_NAME}#>,
        IStatic#{UNIT_NAME}#s<#{UNIT_NAME}#>
    {
        internal bool OmitValueSeparator { get; init; }

        bool IUnitMetadata<#{UNIT_NAME}#>.OmitValueSeparator { get => OmitValueSeparator; init => OmitValueSeparator = value; }

        private #{UNIT_NAME}#(string abbreviation, string name, #{VALUE_TYPE}# factorToBase, bool isPrefixAllowed, #{UNIT_NAME}#? source = default, int prefixPower = 0) : base(abbreviation, name, factorToBase, isPrefixAllowed, source, prefixPower)
        {
        }

        private #{UNIT_NAME}#(string abbreviation, string name, #{VALUE_TYPE}# factorToBase, #{VALUE_TYPE}# offsetToBase, bool isPrefixAllowed, #{UNIT_NAME}#? source = default, int prefixPower = 0) : base(abbreviation, name, factorToBase, offsetToBase, isPrefixAllowed, source, prefixPower)
        {
        }

        private #{UNIT_NAME}#(string abbreviation, string name, Func<#{VALUE_TYPE}#, #{VALUE_TYPE}#> conversionToSI, Func<#{VALUE_TYPE}#, #{VALUE_TYPE}#> conversionFromSI) : base(abbreviation, name, conversionToSI, conversionFromSI)
        {
        }

        /// <inheritdoc />
        protected override #{UNIT_NAME}# Create(string abbreviation, string name, #{VALUE_TYPE}# factor, #{VALUE_TYPE}# offset, bool isPrefixAllowed)
        {
            return new #{UNIT_NAME}#(abbreviation, name, factor, offset, isPrefixAllowed);
        }

        /// <inheritdoc />
        protected override #{UNIT_NAME}# Create(string abbreviation, string name, #{VALUE_TYPE}# factor, #{VALUE_TYPE}# offset, #{UNIT_NAME}# source, int prefixPower)
        {
            return new #{UNIT_NAME}#(abbreviation, name, factor, offset, false, source, prefixPower);
        }

        /// <inheritdoc />
        protected override #{UNIT_NAME}# Create(string abbreviation, string name, Func<#{VALUE_TYPE}#, #{VALUE_TYPE}#> conversionToSI, Func<#{VALUE_TYPE}#, #{VALUE_TYPE}#> conversionFromSI)
        {
            return new #{UNIT_NAME}#(abbreviation, name, conversionToSI, conversionFromSI);
        }

        /// <inheritdoc />
        static #{UNIT_NAME}#[] IUnitMetadata<#{UNIT_NAME}#>.GetDeclaredUnits()
        {
            return [
                #{UNITS}#]; 
        }

        static bool IUnitMetadata<#{UNIT_NAME}#>.TryParseDeclaredUnit(ReadOnlySpan<char> s, IFormatProvider? provider, global::Quantify.NET.Parsing.ParsingOptions options, [MaybeNullWhen(false)] out #{UNIT_NAME}# result)
        {
            var compareInfo = (provider as CultureInfo ?? CultureInfo.CurrentCulture).CompareInfo;
            var matchAbbreviation = options.Accepts(global::Quantify.NET.Parsing.ParsingOptions.ParseMode.ByAbbreviation);
            var matchName = options.Accepts(global::Quantify.NET.Parsing.ParsingOptions.ParseMode.ByName);
            #{DECLARED_UNIT_PARSER}#
            result = null;
            return false;
        }

        #{COMPOSITE_UNIT_PARSER}#

        static string? IUnitMetadata<#{UNIT_NAME}#>.GetDeclaredUnitKey(#{UNIT_NAME}# unit)
        {
            #{DECLARED_UNIT_KEYS}#
            return null;
        }

        /// <summary>
        ///     Explicitly converts a string to a unit using invariant culture.
        /// </summary>
        /// <param name=""unit""></param>
        public static explicit operator #{UNIT_NAME}#(string unit)
        {
            return Parse(unit, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// The composite builder class for #{UNIT_NAME}#.
        /// </summary>
        public sealed class CompositeUnitBuilder :
            CompositeUnitBuilderExtended<CompositeUnitBuilder, None, #{UNIT_NAME}#>,
            ICompositeUnitBuilder<CompositeUnitBuilder, None, #{UNIT_NAME}#>,
            IPrefixedUnitBuilder<CompositeUnitBuilder, IPrefixable#{UNIT_NAME}#s<#{UNIT_NAME}#>>
        {
            private CompositeUnitBuilder(None precedingUnit) : base(precedingUnit)
            {
            }

            private CompositeUnitBuilder(MetricUnitPrefix prefix) : base(prefix)
            {
            }

            /// <inheritdoc />
            static IPrefixable#{UNIT_NAME}#s<#{UNIT_NAME}#> IPrefixedUnitBuilder<CompositeUnitBuilder, IPrefixable#{UNIT_NAME}#s<#{UNIT_NAME}#>>.Create(
                MetricUnitPrefix prefix)
            {
                return new CompositeUnitBuilder(prefix);
            }

            /// <inheritdoc />
            public static CompositeUnitBuilder Create(None precedingUnit)
            {
                return new CompositeUnitBuilder(precedingUnit);
            }

            /// <inheritdoc />
            public static implicit operator CompositeUnitBuilder(None unit)
            {
                return new CompositeUnitBuilder(unit);
            }
        }

        /// <summary>
        /// The composite builder class for #{UNIT_NAME}#.
        /// </summary>
        public sealed class CompositeUnitBuilder<TUnitIn, TCompositeUnit> : 
            CompositeUnitBuilderBase<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, TUnitIn, TCompositeUnit>,
            ICompositeUnit<None, TUnitIn>,
            ICompositeUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, TUnitIn, #{UNIT_NAME}#>,
            IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, IPrefixableBase#{UNIT_NAME}#s<TCompositeUnit>>
            where TCompositeUnit : ICompositeUnit<TUnitIn, #{UNIT_NAME}#>
        {
            private CompositeUnitBuilder(TUnitIn precedingUnit) : base(precedingUnit)
            {
            }

            private CompositeUnitBuilder(MetricUnitPrefix prefix) : base(prefix)
            {
            }

            /// <inheritdoc />
            static IPrefixableBase#{UNIT_NAME}#s<TCompositeUnit> IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, IPrefixableBase#{UNIT_NAME}#s<TCompositeUnit>>.Create(
                MetricUnitPrefix prefix)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(prefix);
            }

            /// <inheritdoc />
            public static CompositeUnitBuilder<TUnitIn, TCompositeUnit> Create(TUnitIn precedingUnit)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(precedingUnit);
            }

            /// <inheritdoc />
            public static implicit operator CompositeUnitBuilder<TUnitIn, TCompositeUnit>(TUnitIn unit)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(unit);
            }

            /// <inheritdoc />
            public static ICompositeUnit<None, TUnitIn> CreateFrom(None unit1, TUnitIn unit2)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(unit2);
            }

            /// <inheritdoc />
            bool ICompositeUnit<None, TUnitIn>.TryGetComponents([NotNullWhen(true)] out None? unit1, [NotNullWhen(true)] out TUnitIn? unit2)
            {
                throw new NotSupportedException();
            }
        }

        /// <summary>
        /// The composite builder class for #{UNIT_NAME}#.
        /// </summary>
        public sealed class CompositeUnitBuilder<TUnitIn1, TUnitIn2, TCompositeUnit> : 
            CompositeUnitBuilderBase<CompositeUnitBuilder<TUnitIn1, TUnitIn2, TCompositeUnit>, IntermediateComposedUnit<TUnitIn1, TUnitIn2>, TCompositeUnit>,
            ICompositeUnitBuilder<CompositeUnitBuilder<TUnitIn1, TUnitIn2, TCompositeUnit>, TUnitIn1, TUnitIn2, #{UNIT_NAME}#>,
            IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn1, TUnitIn2, TCompositeUnit>, IPrefixableBase#{UNIT_NAME}#s<TCompositeUnit>>
            where TCompositeUnit : ICompositeUnit<TUnitIn1, TUnitIn2, #{UNIT_NAME}#>
        {
            private CompositeUnitBuilder(IntermediateComposedUnit<TUnitIn1, TUnitIn2> precedingUnit) : base(precedingUnit)
            {
            }

            private CompositeUnitBuilder(MetricUnitPrefix prefix) : base(prefix)
            {
            }

            /// <inheritdoc />
            static IPrefixableBase#{UNIT_NAME}#s<TCompositeUnit> IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn1, TUnitIn2, TCompositeUnit>, IPrefixableBase#{UNIT_NAME}#s<TCompositeUnit>>.Create(
                MetricUnitPrefix prefix)
            {
                return new CompositeUnitBuilder<TUnitIn1, TUnitIn2, TCompositeUnit>(prefix);
            }

            /// <inheritdoc />
            public static CompositeUnitBuilder<TUnitIn1, TUnitIn2, TCompositeUnit> Create(IntermediateComposedUnit<TUnitIn1, TUnitIn2> precedingUnit)
            {
                return new CompositeUnitBuilder<TUnitIn1, TUnitIn2, TCompositeUnit>(precedingUnit);
            }

            /// <inheritdoc />
            public static implicit operator CompositeUnitBuilder<TUnitIn1, TUnitIn2, TCompositeUnit>(IntermediateComposedUnit<TUnitIn1, TUnitIn2> unit)
            {
                return new CompositeUnitBuilder<TUnitIn1, TUnitIn2, TCompositeUnit>(unit);
            }

            static ICompositeUnit<TUnitIn1, TUnitIn2> ICompositeUnit<TUnitIn1, TUnitIn2>.CreateFrom(TUnitIn1 unit1, TUnitIn2 unit2)
            {
                return Create((IntermediateComposedUnit<TUnitIn1, TUnitIn2>)IntermediateComposedUnit<TUnitIn1, TUnitIn2>.CreateFrom(unit1, unit2));
            }

            bool ICompositeUnit<TUnitIn1, TUnitIn2>.TryGetComponents([NotNullWhen(true)] out TUnitIn1? unit1, [NotNullWhen(true)] out TUnitIn2? unit2)
            {
                throw new NotSupportedException();
            }
        }

        /// <summary>
        ///     The composite builder class for #{UNIT_NAME}#.
        /// </summary>
        public sealed class CompositeUnitBuilder<TUnitIn1, TUnitIn2, TUnitIn3, TCompositeUnit> :
            CompositeUnitBuilderBase<CompositeUnitBuilder<TUnitIn1, TUnitIn2, TUnitIn3, TCompositeUnit>, IntermediateComposedUnit<TUnitIn1, TUnitIn2, TUnitIn3>, TCompositeUnit>,
            ICompositeUnitBuilder<CompositeUnitBuilder<TUnitIn1, TUnitIn2, TUnitIn3, TCompositeUnit>, TUnitIn1, TUnitIn2, TUnitIn3, #{UNIT_NAME}#>,
            IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn1, TUnitIn2, TUnitIn3, TCompositeUnit>, IPrefixableBase#{UNIT_NAME}#s<TCompositeUnit>>
            where TCompositeUnit : ICompositeUnit<TUnitIn1, TUnitIn2, TUnitIn3, #{UNIT_NAME}#>
        {
            private CompositeUnitBuilder(IntermediateComposedUnit<TUnitIn1, TUnitIn2, TUnitIn3> precedingUnit) : base(precedingUnit)
            {
            }

            private CompositeUnitBuilder(MetricUnitPrefix prefix) : base(prefix)
            {
            }

            /// <inheritdoc />
            public static CompositeUnitBuilder<TUnitIn1, TUnitIn2, TUnitIn3, TCompositeUnit> Create(IntermediateComposedUnit<TUnitIn1, TUnitIn2, TUnitIn3> unit1)
            {
                return new CompositeUnitBuilder<TUnitIn1, TUnitIn2, TUnitIn3, TCompositeUnit>(unit1);
            }

            /// <inheritdoc />
            public static implicit operator CompositeUnitBuilder<TUnitIn1, TUnitIn2, TUnitIn3, TCompositeUnit>(IntermediateComposedUnit<TUnitIn1, TUnitIn2, TUnitIn3> unit)
            {
                return new CompositeUnitBuilder<TUnitIn1, TUnitIn2, TUnitIn3, TCompositeUnit>(unit);
            }


            /// <inheritdoc />
            public static ICompositeUnit<IntermediateComposedUnit<TUnitIn1, TUnitIn2>, TUnitIn3> CreateFrom(IntermediateComposedUnit<TUnitIn1, TUnitIn2> unit1, TUnitIn3 unit2)
            {
                return new CompositeUnitBuilder<TUnitIn1, TUnitIn2, TUnitIn3, TCompositeUnit>(new IntermediateComposedUnit<TUnitIn1, TUnitIn2, TUnitIn3>(unit1.Unit1, unit1.Unit2, unit2));
            }

            /// <inheritdoc />
            public bool TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<TUnitIn1, TUnitIn2>? unit1, [NotNullWhen(true)] out TUnitIn3? unit2)
            {
                throw new NotSupportedException();
            }

            /// <inheritdoc />
            public static ICompositeUnit<TUnitIn1, TUnitIn2, TUnitIn3> CreateFrom(TUnitIn1 unit1, TUnitIn2 unit2, TUnitIn3 unit3)
            {
                return new CompositeUnitBuilder<TUnitIn1, TUnitIn2, TUnitIn3, TCompositeUnit>(new IntermediateComposedUnit<TUnitIn1, TUnitIn2, TUnitIn3>(unit1, unit2, unit3));
            }

            /// <inheritdoc />
            public bool TryGetComponents([NotNullWhen(true)] out TUnitIn1? unit1, [NotNullWhen(true)] out TUnitIn2? unit2, [NotNullWhen(true)] out TUnitIn3? unit3)
            {
                throw new NotSupportedException();
            }

            /// <inheritdoc />
            static IPrefixableBase#{UNIT_NAME}#s<TCompositeUnit>
                IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn1, TUnitIn2, TUnitIn3, TCompositeUnit>, IPrefixableBase#{UNIT_NAME}#s<TCompositeUnit>>.Create(MetricUnitPrefix prefix)
            {
                return new CompositeUnitBuilder<TUnitIn1, TUnitIn2, TUnitIn3, TCompositeUnit>(prefix);
            }
        }

        /// <summary>
        /// The composite builder class for #{UNIT_NAME}#.
        /// </summary>
        public abstract partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            CompositeUnitBuilderBase<TSelf, TUnitIn, TCompositeUnit>,
            I#{UNIT_NAME}#s<TCompositeUnit>
            where TCompositeUnit : ICompositeUnit<TUnitIn, #{UNIT_NAME}#>
            where TSelf : CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit>
        {
            /// <summary>
            /// Creates a new composite builder class for #{UNIT_NAME}# with a specified preceding unit.
            /// </summary>
            protected CompositeUnitBuilderExtended(TUnitIn precedingUnit) : base(precedingUnit)
            {
            }

            /// <summary>
            /// Creates a new composite builder class for #{UNIT_NAME}# with a specfied prefix.
            /// </summary>
            protected CompositeUnitBuilderExtended(MetricUnitPrefix prefix) : base(prefix)
            {
            }
        }

        /// <summary>
        /// The composite builder class for #{UNIT_NAME}#.
        /// </summary>
        public abstract class CompositeUnitBuilderBase<TSelf, TUnitIn, TCompositeUnit> :
            PrefixedCompositeUnitBuilder<IPrefixableBase#{UNIT_NAME}#s<TCompositeUnit>>,
            IBase#{UNIT_NAME}#s<TCompositeUnit>
            where TCompositeUnit : ICompositeUnit<TUnitIn, #{UNIT_NAME}#>
            where TSelf : CompositeUnitBuilderBase<TSelf, TUnitIn, TCompositeUnit>
        {
            /// <summary>
            /// The preceding unit of the composite unit.
            /// </summary>
            protected readonly TUnitIn _precedingUnit;

            /// <summary>
            /// The prefix of the composite unit.
            /// </summary>
            protected MetricUnitPrefix _prefix = MetricUnitPrefix.None;

            /// <summary>
            /// Creates a new composite builder class for #{UNIT_NAME}# with a specified preceding unit.
            /// </summary>
            protected CompositeUnitBuilderBase(TUnitIn precedingUnit)
            {
                _precedingUnit = precedingUnit;
            }

            /// <summary>
            /// Creates a new composite builder class for #{UNIT_NAME}# with a specfied prefix.
            /// </summary>
            protected CompositeUnitBuilderBase(MetricUnitPrefix prefix)
            {
                if (typeof(TUnitIn) != typeof(None))
                {
                    throw new InvalidOperationException(""Expected a None unit as preceding unit."");
                }

                _precedingUnit = default!;
                _prefix = prefix;
            }

            #{PREFIXABLE_UNIT_IMPLEMENTATIONS}#

            /// <inheritdoc />
            public override IPrefixableBase#{UNIT_NAME}#s<TCompositeUnit> Create(MetricUnitPrefix prefix)
            {
                var builder = (TSelf)MemberwiseClone();
                builder._prefix = prefix;
                return builder;
            }
        }

        /// <summary>
        /// Contains all base units of #{UNIT_NAME}#.
        /// </summary>
        public interface IBase#{UNIT_NAME}#s<out TCompositeUnit> : IPrefixableBase#{UNIT_NAME}#s<TCompositeUnit>
        {
            #{NON_PREFIXABLE_UNITS}#
        }

        /// <summary>
        /// Contains all base and extended units of #{UNIT_NAME}#.
        /// </summary>
        public partial interface I#{UNIT_NAME}#s<out TCompositeUnit> : IBase#{UNIT_NAME}#s<TCompositeUnit>, IPrefixable#{UNIT_NAME}#s<TCompositeUnit>
        {
            
        }

        /// <summary>
        /// Contains all base prefixable units of #{UNIT_NAME}#.
        /// </summary>
        public interface IPrefixableBase#{UNIT_NAME}#s<out TCompositeUnit>
        {
            #{PREFIXABLE_UNITS}#
        }

        /// <summary>
        /// Contains all base and extended prefixable units of #{UNIT_NAME}#.
        /// </summary>
        public partial interface IPrefixable#{UNIT_NAME}#s<out TCompositeUnit> : IPrefixableBase#{UNIT_NAME}#s<TCompositeUnit>
        {
            
        }

        /// <summary>
        /// Contains all base units of #{UNIT_NAME}# as static properties.
        /// </summary>
        public interface IStatic#{UNIT_NAME}#s<out TCompositeUnit>
        {
            #{COMPOSITE_UNIT_INTERFACES}#
        }
    }
}
";

        internal static readonly HashSet<string> MetricPrefixes =
        [
            "Quetta", "Ronna", "Yotta", "Zetta", "Exa", "Peta", "Tera", "Giga", "Mega", "Kilo", "Hecto", "Deca",
            "Deci", "Centi", "Milli", "Micro", "Nano", "Pico", "Femto", "Atto", "Zepto", "Yocto", "Ronto", "Quecto"
        ];

        /// <summary>
        /// The name of the generated <c>IPrefixable#{UNIT_NAME}#s</c> interface (see <see cref="UnitSource"/>), which holds
        /// the unit's [Prefixable] units plus everything its source-declared partial counterpart inherits.
        /// </summary>
        internal static string GetPrefixableUnitsInterfaceName(string unitName) => $"IPrefixable{unitName}s";

        /// <summary>
        /// The name of the generated <c>IPrefixableBase#{UNIT_NAME}#s</c> interface (see <see cref="UnitSource"/>), which holds
        /// only the unit's [Prefixable] units.
        /// </summary>
        internal static string GetPrefixableBaseUnitsInterfaceName(string unitName) => $"IPrefixableBase{unitName}s";

        private sealed class QuantityBuilderNode
        {
            public QuantityBuilderNode(string name, string[] path)
            {
                Name = name;
                Path = path;
                ClassName = string.Concat(path) + "Builder";
            }

            public string Name { get; }
            public string[] Path { get; }
            public string ClassName { get; set; }
            public Dictionary<string, QuantityBuilderNode> Children { get; } = new(StringComparer.Ordinal);
            public List<(QuantityToGenerate Quantity, QuantityBuilderPath Path)> Terminals { get; } = [];
            public bool SupportsPrefix => Terminals.Any(static t => t.Path.PrefixedUnitExpressionFormat is not null) || Children.Values.Any(static c => c.SupportsPrefix);
        }

        public static string? GetQuantityBuilderExtensionsSource(IReadOnlyList<QuantityToGenerate> quantities)
        {
            var roots = new Dictionary<string, QuantityBuilderNode>(StringComparer.Ordinal);
            foreach (QuantityToGenerate quantity in quantities)
            {
                foreach (QuantityBuilderPath path in quantity.BuilderPaths)
                {
                    QuantityBuilderNode? node = null;
                    for (int i = 0; i < path.Segments.Length; i++)
                    {
                        string segment = path.Segments[i];
                        Dictionary<string, QuantityBuilderNode> nodes = node?.Children ?? roots;
                        if (!nodes.TryGetValue(segment, out QuantityBuilderNode? next))
                        {
                            next = new QuantityBuilderNode(segment, [.. path.Segments.Take(i + 1)]);
                            nodes.Add(segment, next);
                        }

                        node = next;
                    }

                    node?.Terminals.Add((quantity, path));
                }
            }

            if (roots.Count == 0)
            {
                return null;
            }

            AssignUniqueClassNames(roots.Values);

            var source = new StringBuilder();
            source.AppendLine("#nullable enable");
            source.AppendLine();
            source.AppendLine("using System;");
            source.AppendLine("using System.Numerics;");
            source.AppendLine("using Quantify.NET.Quantities;");
            source.AppendLine("using Quantify.NET.Quantities.Units.Base.Composition;");
            source.AppendLine();
            source.AppendLine("namespace Quantify.NET.Extensions.Builders");
            source.AppendLine("{");
            source.AppendLine("    /// <summary>");
            source.AppendLine("    /// Extension methods for building quantities fluently.");
            source.AppendLine("    /// </summary>");
            source.AppendLine("    public static class QuantityBuilderExtensions");
            source.AppendLine("    {");
            source.AppendLine("        extension<TValue>(TValue value) where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>");
            source.AppendLine("        {");
            foreach (QuantityBuilderNode root in roots.Values.OrderBy(static r => r.Name, StringComparer.Ordinal))
            {
                AppendQuantityPropertyDocumentation(source, root, "            ");
                source.AppendLine($"            public {root.ClassName}<TValue> {root.Name} => new(value, MetricUnitPrefix.None);");
            }

            source.AppendLine();
            foreach (string prefix in MetricPrefixes)
            {
                source.AppendLine($"            /// <summary>");
                source.AppendLine($"            /// Applies the {prefix} prefix to the quantity.");
                source.AppendLine($"            /// </summary>");
                source.AppendLine($"            public PrefixBuilder<TValue> {prefix} => new(value, MetricUnitPrefix.{prefix});");
            }

            source.AppendLine("        }");
            source.AppendLine();
            source.AppendLine("        /// <summary>");
            source.AppendLine("        /// The builder class for prefixed quantities.");
            source.AppendLine("        /// </summary>");
            source.AppendLine("        public sealed class PrefixBuilder<TValue> where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>");
            source.AppendLine("        {");
            source.AppendLine("            private readonly TValue _value;");
            source.AppendLine("            private readonly MetricUnitPrefix _prefix;");
            source.AppendLine();
            source.AppendLine("            internal PrefixBuilder(TValue value, MetricUnitPrefix prefix)");
            source.AppendLine("            {");
            source.AppendLine("                _value = value;");
            source.AppendLine("                _prefix = prefix;");
            source.AppendLine("            }");
            source.AppendLine();
            foreach (QuantityBuilderNode root in roots.Values.Where(static r => r.SupportsPrefix).OrderBy(static r => r.Name, StringComparer.Ordinal))
            {
                AppendQuantityPropertyDocumentation(source, root, "            ");
                source.AppendLine($"            public {root.ClassName}<TValue> {root.Name} => new(_value, _prefix);");
            }

            source.AppendLine("        }");
            source.AppendLine();
            foreach (QuantityBuilderNode root in roots.Values.OrderBy(static r => r.Name, StringComparer.Ordinal))
            {
                AppendQuantityBuilderNode(source, root);
            }

            source.AppendLine("    }");
            source.AppendLine("}");
            return source.ToString();
        }

        /// <summary>
        /// Concatenated segment names can collide, e.g. the declared unit WattHour and the composed path Watt.Hour.
        /// Shorter paths keep the concatenated name, longer colliding paths get their segments separated by underscores.
        /// </summary>
        private static void AssignUniqueClassNames(IEnumerable<QuantityBuilderNode> roots)
        {
            var nodes = new List<QuantityBuilderNode>();
            var pending = new Stack<QuantityBuilderNode>(roots);
            while (pending.Count > 0)
            {
                QuantityBuilderNode node = pending.Pop();
                nodes.Add(node);
                foreach (QuantityBuilderNode child in node.Children.Values)
                {
                    pending.Push(child);
                }
            }

            var usedNames = new HashSet<string>(StringComparer.Ordinal) { "PrefixBuilder" };
            foreach (QuantityBuilderNode node in nodes
                         .OrderBy(static n => n.Path.Length)
                         .ThenBy(static n => string.Join(".", n.Path), StringComparer.Ordinal))
            {
                if (usedNames.Add(node.ClassName))
                {
                    continue;
                }

                string separatedName = string.Join("_", node.Path) + "Builder";
                string className = separatedName;
                for (int suffix = 2; !usedNames.Add(className); suffix++)
                {
                    className = separatedName + suffix;
                }

                node.ClassName = className;
            }
        }

        private static void AppendQuantityBuilderNode(StringBuilder source, QuantityBuilderNode node)
        {
            source.AppendLine("        /// <summary>");
            source.AppendLine($"        /// The builder class for {node.ClassName}.");
            source.AppendLine("        /// </summary>");
            source.AppendLine($"        public sealed class {node.ClassName}<TValue> where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>");
            source.AppendLine("        {");
            source.AppendLine("            private readonly TValue _value;");
            source.AppendLine("            private readonly MetricUnitPrefix _prefix;");
            source.AppendLine();
            source.AppendLine($"            internal {node.ClassName}(TValue value, MetricUnitPrefix prefix)");
            source.AppendLine("            {");
            source.AppendLine("                _value = value;");
            source.AppendLine("                _prefix = prefix;");
            source.AppendLine("            }");

            foreach (QuantityBuilderNode child in node.Children.Values.OrderBy(static c => c.Name, StringComparer.Ordinal))
            {
                source.AppendLine();
                AppendQuantityPropertyDocumentation(source, child, "            ");
                source.AppendLine($"            public {child.ClassName}<TValue> {child.Name} => new(_value, _prefix);");
            }

            foreach (var terminal in node.Terminals
                         .GroupBy(static t => t.Quantity.GenericQuantityType, StringComparer.Ordinal)
                         .Select(static g => g.First())
                         .OrderBy(static t => t.Quantity.GenericQuantityType, StringComparer.Ordinal))
            {
                QuantityToGenerate quantity = terminal.Quantity;
                QuantityBuilderPath path = terminal.Path;
                string unitType = quantity.TUnit!;
                string getterName = "Get" + quantity.UnitName;
                source.AppendLine();
                source.AppendLine("            /// <summary>");
                source.AppendLine($"            /// Converts the builder to a {quantity.GenericQuantityType?.Replace('<', '{').Replace('>', '}')}.");
                source.AppendLine("            /// </summary>");
                source.AppendLine($"            public static implicit operator {quantity.GenericQuantityType}({node.ClassName}<TValue> builder)");
                source.AppendLine("            {");
                source.AppendLine($"                return {quantity.GenericQuantityType}.Of(builder._value, builder.{getterName}());");
                source.AppendLine("            }");

                if (quantity.NonGenericQuantityType is not null)
                {
                    source.AppendLine();
                    source.AppendLine("            /// <summary>");
                    source.AppendLine($"            /// Converts the builder to a {quantity.NonGenericQuantityType}.");
                    source.AppendLine("            /// </summary>");
                    source.AppendLine($"            public static implicit operator {quantity.NonGenericQuantityType}({node.ClassName}<TValue> builder)");
                    source.AppendLine("            {");
                    source.AppendLine($"                return {quantity.NonGenericQuantityType}.Of(double.CreateChecked(builder._value), builder.{getterName}());");
                    source.AppendLine("            }");
                }

                source.AppendLine();
                source.AppendLine($"            private {unitType} {getterName}()");
                source.AppendLine("            {");
                if (path.PrefixedUnitExpressionFormat is not null && path.Segments.Length == 1)
                {
                    source.AppendLine($"                return {path.UnitExpression}.GetPrefixedUnit(_prefix);");
                }
                else
                {
                    source.AppendLine($"                if (_prefix == MetricUnitPrefix.None) return {path.UnitExpression};");
                    if (path.PrefixedUnitLookupExpression is not null)
                    {
                        source.AppendLine($"                return {path.PrefixedUnitLookupExpression};");
                    }
                    else
                    {
                        if (path.PrefixedUnitExpressionFormat is not null)
                        {
                            foreach (string prefix in MetricPrefixes)
                            {
                                source.AppendLine($"                if (_prefix == MetricUnitPrefix.{prefix}) return {string.Format(path.PrefixedUnitExpressionFormat, prefix)};");
                            }
                        }

                        source.AppendLine("                throw new InvalidOperationException(\"The selected unit does not support metric prefixes.\");");
                    }
                }
                source.AppendLine("            }");
            }

            source.AppendLine("        }");
            source.AppendLine();
            foreach (QuantityBuilderNode child in node.Children.Values.OrderBy(static c => c.Name, StringComparer.Ordinal))
            {
                AppendQuantityBuilderNode(source, child);
            }
        }

        private static void AppendQuantityPropertyDocumentation(StringBuilder source, QuantityBuilderNode node, string indentation)
        {
            string[] quantityNames =
            [
                .. node.Terminals
                    .Select(static terminal => terminal.Quantity.Name)
                    .Where(static name => name is not null)
                    .Distinct(StringComparer.Ordinal)
                    .OrderBy(static name => name, StringComparer.Ordinal)
                    .Select(static name => name!),
            ];
            if (quantityNames.Length == 0)
            {
                source.AppendLine($"{indentation}/// <summary>");
                source.AppendLine($"{indentation}/// Gets a builder that continues building from {node.Name}.");
                source.AppendLine($"{indentation}/// </summary>");
                return;
            }

            string resultingQuantities = quantityNames.Length == 1
                ? $"a <see cref=\"{quantityNames[0]}{{TValue}}\"/> or <see cref=\"{quantityNames[0]}\"/> quantity"
                : $"{string.Join(", ", quantityNames.Select(static name => $"<see cref=\"{name}{{TValue}}\"/>"))} quantities";
            source.AppendLine($"{indentation}/// <summary>");
            source.AppendLine($"{indentation}/// Gets a builder that produces {resultingQuantities} when implicitly converted.");
            source.AppendLine($"{indentation}/// </summary>");
        }

        public static string GetQuantitySource(QuantityToGenerate quantity)
        {
            var builder = new StringBuilder(QuantitySource);

            string otherType = quantity.TOtherSelf!;

            if (quantity.IncludeGenericQuantityMethods)
            {
                builder.Replace("#{GENERIC_QUANTITY_METHODS}#",
                        """
                    /// <summary>
                            /// Creates a new instance of #{QUANTITY_NAME}# with the given value and unit.
                            /// </summary>
                            public static implicit operator #{QUANTITY_NAME}#(#{QUANTITY_TYPE}# value) => new #{QUANTITY_NAME}#(double.CreateChecked(value.Value), value.Unit);
                            
                            /// <summary>
                            /// Creates a new instance of #{QUANTITY_NAME}# with the given value and unit.
                            /// </summary>
                            public static explicit operator #{QUANTITY_TYPE}#(#{QUANTITY_NAME}# value) => Of(#{QUANTITY_VALUE}#.CreateChecked(value.Value), value.Unit);
                            
                    """);
            }
            else
            {
                builder.Replace("#{GENERIC_QUANTITY_METHODS}#", string.Empty);
            }

            builder.Replace("#{RATIO_OPERATORS}#", GetRatioOperatorsSource(quantity));

            var source = builder
                .Replace("#{NAMESPACE}#", quantity.Namespace!)
                .Replace("#{QUANTITY_DECLARATION}#", quantity.Declaration!)
                .Replace("#{QUANTITY_NAME}#", quantity.Name!)
                .Replace("#{QUANTITY_TYPE}#", quantity.TSelf!)
                .Replace("#{QUANTITY_OTHER_TYPE}#", otherType)
                .Replace("#{QUANTITY_VALUE}#", quantity.TValue!)
                .Replace("#{QUANTITY_UNIT}#", quantity.TUnit!)
                .Replace("#{QUANTITY_LEFT_DELTA_UNIT}#", quantity.IsDeltaUnitProvidedByUnit
                    ? $"{quantity.TUnit}.CreateFrom(left.Unit)"
                    : $"left.Unit.AsDelta<{quantity.TDeltaUnit}>()")
                .Replace("#{QUANTITY_DELTA}#", quantity.TDelta!)
                .Replace("#{QUANTITY_DELTA_UNIT}#", quantity.TDeltaUnit!)
                .Replace("#{RATIO_TYPE}#", quantity.TRatio!)
                .ToString();

            return source;
        }

        /// <summary>
        /// Generates the operators to scale a quantity by a ratio (e.g. 10 m * 25 % = 2.5 m). Quantities relative to a reference point
        /// (e.g. temperature or gauge pressure) are excluded, because their scaled value depends on the reference point.
        /// </summary>
        private static string GetRatioOperatorsSource(QuantityToGenerate quantity)
        {
            if (!quantity.IsLinear)
            {
                return string.Empty;
            }

            var source = new StringBuilder("""
                /// <summary>
                        /// Scales the #{QUANTITY_NAME}# by a ratio, e.g. multiplying by 25 % results in a quarter of the value. The result keeps the unit of the left operand.
                        /// </summary>
                        public static #{QUANTITY_TYPE}# operator *(#{QUANTITY_TYPE}# left, #{RATIO_TYPE}# right)
                        {
                            return new #{QUANTITY_TYPE}#(left.Value * right.ConvertTo(global::Quantify.NET.Quantities.Units.RatioUnit.BaseUnit).Value, left.Unit);
                        }
                """);

            // A ratio multiplied by a ratio is already covered by the operator above, and a ratio divided by a ratio is already
            // covered by the division of two quantities of the same type
            if (quantity.TSelf != quantity.TRatio)
            {
                source.Append("""


                            /// <summary>
                            /// Scales the #{QUANTITY_NAME}# by a ratio, e.g. multiplying by 25 % results in a quarter of the value. The result keeps the unit of the #{QUANTITY_NAME}#.
                            /// </summary>
                            public static #{QUANTITY_TYPE}# operator *(#{RATIO_TYPE}# left, #{QUANTITY_TYPE}# right)
                            {
                                return right * left;
                            }

                            /// <summary>
                            /// Scales the #{QUANTITY_NAME}# by the inverse of a ratio, e.g. dividing by 25 % results in four times the value. The result keeps the unit of the left operand.
                            /// </summary>
                            public static #{QUANTITY_TYPE}# operator /(#{QUANTITY_TYPE}# left, #{RATIO_TYPE}# right)
                            {
                                return new #{QUANTITY_TYPE}#(left.Value / right.ConvertTo(global::Quantify.NET.Quantities.Units.RatioUnit.BaseUnit).Value, left.Unit);
                            }
                    """);
            }

            return source.ToString();
        }

        public static string GetUnitSource(UnitToGenerate unit)
        {
            var builder = new StringBuilder(UnitSource);

            var nonPrefixableUnitProperties = new StringBuilder();
            foreach (string u in unit.NonPrefixableUnits.Where(u => !u.Contains('.')))
            {
                nonPrefixableUnitProperties.AppendLine("/// <summary>").Append("            ");
                nonPrefixableUnitProperties.AppendLine($"/// Continues composing a new unit using {u}").Append("            ");
                nonPrefixableUnitProperties.AppendLine("/// </summary>").Append("            ");
                nonPrefixableUnitProperties.AppendLine($"public TCompositeUnit {u} {{ get; }}").Append("            ");
            }

            var prefixableUnitProperties = new StringBuilder();
            foreach (var u in unit.PrefixableUnits.Where(u => !u.Contains('.')))
            {
                prefixableUnitProperties.AppendLine("/// <summary>").Append("            ");
                prefixableUnitProperties.AppendLine($"/// Continues composing a new unit using {u}").Append("            ");
                prefixableUnitProperties.AppendLine("/// </summary>").Append("            ");
                prefixableUnitProperties.AppendLine($"public TCompositeUnit {u} {{ get; }}").Append("            ");
            }

            var prefixableUnitImplementations = new StringBuilder();
            var compositeUnitInterfaces = new StringBuilder();
            foreach (var u in unit.PrefixableUnits.Concat(unit.NonPrefixableUnits).Where(u => !u.Contains('.')))
            {
                compositeUnitInterfaces.AppendLine("/// <summary>").Append("            ");
                compositeUnitInterfaces.AppendLine($"/// Starts composing a new unit using {u}").Append("            ");
                compositeUnitInterfaces.AppendLine("/// </summary>").Append("            ");
                compositeUnitInterfaces.AppendLine($"public static abstract TCompositeUnit {u} {{ get; }}").Append("            ");

                prefixableUnitImplementations.AppendLine("/// <inheritdoc/>").Append("            ");
                prefixableUnitImplementations.AppendLine($"public TCompositeUnit {u} => (TCompositeUnit)TCompositeUnit.CreateFrom(_precedingUnit, {unit.Name}.{u}.GetPrefixedUnit(_prefix));").Append("            ");
            }

            var unitsStringBuilder = new StringBuilder();
            var declaredUnitParser = new StringBuilder();
            var declaredUnitKeys = new StringBuilder();
            var compositeUnitParser = new StringBuilder();

            foreach (var u in unit.PrefixableUnits.Concat(unit.NonPrefixableUnits).Concat(unit.NonCompositeUnits))
            {
                if (unit.UnitNames.TryGetValue(u, out var unitName))
                {
                    AppendUnit(u, unitName.Abbreviation, unitName.Name);
                }
                else
                {
                    AppendUnit(u, null, null);
                }

                AppendKey(u, $"{unit.Name}.{u}");

                foreach ((string abbreviation, string? name) in unit.AliasUnits[u])
                {
                    var aliasAbbreviation = Escape(abbreviation);
                    string aliasName = name != null ? Escape(name) : "null";
                    string aliasExpression = $"{u}.GetAlias({aliasAbbreviation}, {aliasName})";
                    AppendUnit(aliasExpression, abbreviation, name);

                    // Aliases without a name share the name of the aliased unit
                    if (name != null)
                    {
                        AppendKey(aliasExpression, $"{unit.Name}.{u}@{abbreviation}");
                    }
                }

                unitsStringBuilder.AppendLine().Append("                ");

            }

            var compositionGroups = unit.Compositions.Where(c => !c.Contains("None")).GroupBy(c => c.Length).ToArray();

            compositeUnitParser.AppendLine($"static bool IUnitMetadata<{unit.Name}>.TryParseCompositeUnit(ReadOnlySpan<char> s, IFormatProvider? provider, ParsingOptions options, [MaybeNullWhen(false)] out {unit.Name} result)").Append("        ");
            compositeUnitParser.AppendLine("{").Append("            ");
            if (compositionGroups.Length > 0)
            {
                compositeUnitParser.AppendLine("if (!options.Accepts(ParsingOptions.DenominatorNotations.Canonical))").Append("            ");
                compositeUnitParser.AppendLine("{").Append("            ");
                compositeUnitParser.AppendLine("    result = null;").Append("            ");
                compositeUnitParser.AppendLine("    return false;").Append("            ");
                compositeUnitParser.AppendLine("}").Append("            ");
                compositeUnitParser.AppendLine().Append("            ");
                compositeUnitParser.AppendLine($"Span<Range> parts = stackalloc Range[{compositionGroups.Max(g => g.Key) + 1}];").Append("            ");
                compositeUnitParser.AppendLine("var partCount = s.SplitAny(parts, Constants.GetCompositionCharacters(options.AllowAsciiSubstitution));").Append("            ");
                compositeUnitParser.AppendLine("var acceptedPowerCharacters = Constants.GetPowerCharacters(options.AllowAsciiSubstitution);").Append("            ");
                compositeUnitParser.AppendLine().Append("            ");
                foreach (var g in compositionGroups)
                {
                    compositeUnitParser.AppendLine($"if (partCount == {g.Key})").Append("            ");
                    compositeUnitParser.AppendLine("{").Append("                ");

                    int unitCount = 0;
                    foreach (var c in g)
                    {
                        int index = 0;
                        compositeUnitParser.Append($"if (");
                        StringBuilder resultLine = new($"result = {unit.Name}.CreateFrom(");
                        foreach (var u in c)
                        {
                            if (index > 0)
                            {
                                compositeUnitParser.AppendLine(" && ").Append("                ");
                                resultLine.Append(", ");
                            }
                            compositeUnitParser.Append($"({u}.TryParseCompositeComponent(s[parts[{index}]].TrimEnd(acceptedPowerCharacters), provider, options, out var unit{unitCount}) || {u}.TryParseCompositeComponent(s[parts[{index}]], provider, options, out unit{unitCount}))");
                            resultLine.Append($"unit{unitCount}");
                            index++;
                            unitCount++;
                        }
                        resultLine.AppendLine(");").Append("                ");
                        compositeUnitParser.AppendLine(")").Append("                ");
                        compositeUnitParser.AppendLine("{").Append("                    ");
                        compositeUnitParser.AppendLine(resultLine.ToString()).Append("                    ");
                        compositeUnitParser.AppendLine("if (QuantityHelper.AbbreviationEquals(s, result.Abbreviation)) return true;").Append("                ");
                        compositeUnitParser.AppendLine("}").Append("            ");
                    }
                    compositeUnitParser.AppendLine("}").Append("            ");
                }
            }

            compositeUnitParser.AppendLine("result = null;").Append("            ");
            compositeUnitParser.AppendLine("return false;").Append("        ");
            compositeUnitParser.AppendLine("}");

            void AppendKey(string expression, string key)
            {
                // Units carrying their own name parts (e.g. binary prefixed units) never reach this lookup
                declaredUnitKeys.AppendLine($"if (ReferenceEquals(unit, {expression})) return {Escape(key)};").Append("            ");
            }

            void AppendUnit(string expression, string? abbreviation, string? name)
            {
                unitsStringBuilder.Append(expression).Append(", ");
                if (abbreviation is null && name is null)
                {
                    return;
                }

                declaredUnitParser.AppendLine($"if ((matchAbbreviation && compareInfo.Compare(s, {Escape(abbreviation)}.AsSpan(), CompareOptions.None) == 0){(name is not null ? $" || (matchName && compareInfo.Compare(s, {Escape(name)}.AsSpan(), CompareOptions.None) == 0)" : string.Empty)})").Append("            ");
                declaredUnitParser.AppendLine("{").Append("                ");
                declaredUnitParser.AppendLine($"result = {expression};").Append("                ");
                declaredUnitParser.AppendLine("return true;").Append("            ");
                declaredUnitParser.AppendLine("}").Append("            ");
            }

            string Escape(string? str) => SymbolDisplay.FormatLiteral(str ?? string.Empty, quote: true);

            var source = builder
                .Replace("#{NAMESPACE}#", unit.Namespace!)
                .Replace("#{UNIT_NAME}#", unit.Name!)
                .Replace("#{VALUE_TYPE}#", unit.ValueType!)
                .Replace("#{NON_PREFIXABLE_UNITS}#", nonPrefixableUnitProperties.ToString())
                .Replace("#{PREFIXABLE_UNITS}#", prefixableUnitProperties.ToString())
                .Replace("#{COMPOSITE_UNIT_INTERFACES}#", compositeUnitInterfaces.ToString())
                .Replace("#{PREFIXABLE_UNIT_IMPLEMENTATIONS}#", prefixableUnitImplementations.ToString())
                .Replace("#{UNITS}#", unitsStringBuilder.ToString())
                .Replace("#{DECLARED_UNIT_PARSER}#", declaredUnitParser.ToString())
                .Replace("#{DECLARED_UNIT_KEYS}#", declaredUnitKeys.ToString())
                .Replace("#{COMPOSITE_UNIT_PARSER}#", compositeUnitParser.ToString())
                .ToString();

            return source;
        }

        public static string GetUnitCompositionsSource(UnitCompositionsToGenerate unit)
        {
            var source = new StringBuilder();
            source.AppendLine("#nullable enable");
            source.AppendLine();
            if (unit.Namespace is not null)
            {
                source.AppendLine($"namespace {unit.Namespace}");
                source.AppendLine("{");
            }

            source.AppendLine($"    partial record {unit.Name}");
            source.AppendLine("    {");
            source.AppendLine($"        private static global::Quantify.NET.Quantities.Units.Base.Composition.UnitComposition<{unit.Name}>[]? _compositions;");
            source.AppendLine($"        static global::Quantify.NET.Quantities.Units.Base.Composition.UnitComposition<{unit.Name}>[] global::Quantify.NET.Quantities.Units.Base.Contracts.IUnitMetadata<{unit.Name}>.GetCompositions()");
            source.AppendLine("        {");
            source.AppendLine("            return _compositions ??= [");
            foreach (var composition in unit.Compositions)
            {
                source.AppendLine($"                global::Quantify.NET.Quantities.Units.Base.Composition.UnitComposition.Of<{unit.Name}, {string.Join(", ", composition)}>(),");
            }

            source.AppendLine("            ];");
            source.AppendLine("        }");
            source.AppendLine("    }");
            if (unit.Namespace is not null)
            {
                source.AppendLine("}");
            }

            return source.ToString();
        }

        internal static string? GetQuantityListSource(IReadOnlyList<QuantityToGenerate> quantities)
        {
            StringBuilder source = new();

            source.AppendLine("#nullable enable");
            source.AppendLine();
            source.AppendLine("using System;");
            source.AppendLine("using System.Numerics;");
            source.AppendLine("using System.Collections.Generic;");
            source.AppendLine("using System.Diagnostics.CodeAnalysis;");
            source.AppendLine("using System.Globalization;");
            source.AppendLine("using Quantify.NET.Parsing;");
            source.AppendLine("using Quantify.NET.Quantities;");
            source.AppendLine("using Quantify.NET.Quantities.Base;");
            source.AppendLine("using Quantify.NET.Quantities.Base.Contracts;");
            source.AppendLine("using Quantify.NET.Quantities.Units.Base;");
            source.AppendLine("using Quantify.NET.Quantities.Units.Base.Contracts;");
            source.AppendLine();
            source.AppendLine("namespace Quantify.NET.Quantities");
            source.AppendLine("{");
            source.AppendLine("    /// <summary>");
            source.AppendLine("    /// Contains a list of all known quantities.");
            source.AppendLine("    /// </summary>");
            source.AppendLine("    public static class QuantityList");
            source.AppendLine("    {");
            source.AppendLine("        private static IReadOnlyList<Quantity>? _quantities;");
            source.AppendLine();
            source.AppendLine("        /// <summary>");
            source.AppendLine("        /// Gets a list of all quantities.");
            source.AppendLine("        /// </summary>");
            source.AppendLine("        public static IReadOnlyList<Quantity> GetQuantities()");
            source.AppendLine("        {");
            source.AppendLine("            return _quantities ??= new List<Quantity>");
            source.AppendLine("            {");
            foreach (var quantity in quantities)
            {
                source.AppendLine($"                new Quantity<{quantity.Name}, {quantity.TUnit}>(\"{quantity.Name}\", {quantity.ParsePriority}),");
            }
            source.AppendLine("            }.AsReadOnly();");
            source.AppendLine("        }");
            source.AppendLine("""
                                       /// <summary>
                                       /// 
                                       /// </summary>
                                       public abstract class Quantity
                                       {
                                           /// <summary>
                                           /// Creates a new Quantity
                                           /// </summary>
                                           /// <param name="name"></param>
                                           /// <param name="parsePriority"></param>
                                           protected internal Quantity(string name, int parsePriority = 0)
                                           {
                                               Name = name;
                                               ParsePriority = parsePriority;
                                           }

                                           /// <summary>
                                           /// The name of the quantity
                                           /// </summary>
                                           public string Name { get; }

                                           /// <summary>
                                           /// Priority used to pick this quantity when parsed input matches multiple quantities with the same dimensions. Higher values are preferred.
                                           /// </summary>
                                           internal int ParsePriority { get; }
                                       
                                           /// <summary>
                                           /// Creates a new quantity with the specified backing value type
                                           /// </summary>
                                           /// <typeparam name="TValue"></typeparam>
                                           /// <param name="value"></param>
                                           /// <param name="unit"></param>
                                           /// <returns></returns>
                                           public abstract IQuantity<TValue> Create<TValue>(TValue value, IUnit unit) where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>;
                                           
                                           /// <summary>
                                           /// Gets a list of all units for this quantity
                                           /// </summary>
                                           public abstract IEnumerable<IUnit> EnumerateUnits();

                                           /// <summary>
                                           /// Tries to parse to a unit of the given quantity from the given string representation.
                                           /// </summary>
                                           /// <param name="s">The string representation of the unit.</param>
                                           /// <param name="provider">An optional format provider.</param>
                                           /// <param name="unit">The parsed unit, if successful.</param>
                                           /// <returns>True if the unit was successfully parsed; otherwise, false.</returns>
                                           public abstract bool TryParseUnit(string s, IFormatProvider? provider, [NotNullWhen(true)] out IUnit? unit);

                                           /// <summary>
                                           /// Tries to parse to a unit of the given quantity from the given string representation, using the given parsing options.
                                           /// </summary>
                                           /// <param name="s">The string representation of the unit.</param>
                                           /// <param name="provider">An optional format provider.</param>
                                           /// <param name="options">The parsing options, <see cref="ParsingOptions.Default"/> when <see langword="null"/>.</param>
                                           /// <param name="unit">The parsed unit, if successful.</param>
                                           /// <returns>True if the unit was successfully parsed; otherwise, false.</returns>
                                           public virtual bool TryParseUnit(string s, IFormatProvider? provider, ParsingOptions? options, [NotNullWhen(true)] out IUnit? unit)
                                           {
                                               return TryParseUnit(s, provider, out unit);
                                           }

                                           /// <summary>
                                           /// Tries to parse a unit of the given quantity from the given string representation.
                                           /// </summary>
                                           /// <param name="s">The string representation of the unit.</param>
                                           /// <param name="provider">An optional format provider.</param>
                                           /// <param name="unit">The parsed unit, if successful.</param>
                                           /// <returns>True if the unit was successfully parsed; otherwise, false.</returns>
                                           public abstract bool TryParse<TValue>(string s, IFormatProvider? provider, [NotNullWhen(true)] out IQuantity<TValue>? quantity) where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>;

                                           /// <summary>
                                           /// Tries to parse a quantity of the given quantity type from the given string representation, using the given parsing options for its unit.
                                           /// </summary>
                                           /// <param name="s">The string representation of the quantity.</param>
                                           /// <param name="provider">An optional format provider.</param>
                                           /// <param name="options">The parsing options, <see cref="ParsingOptions.Default"/> when <see langword="null"/>.</param>
                                           /// <param name="quantity">The parsed quantity, if successful.</param>
                                           /// <returns>True if the quantity was successfully parsed; otherwise, false.</returns>
                                           public virtual bool TryParse<TValue>(string s, IFormatProvider? provider, ParsingOptions? options, [NotNullWhen(true)] out IQuantity<TValue>? quantity) where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
                                           {
                                               return TryParse(s, provider, out quantity);
                                           }

                                           /// <summary>
                                           /// Gets the dimensions of the quantity.
                                           /// </summary>
                                           public abstract Dimensions GetDimensions();
                                       }
                                       
                                       internal class Quantity<TQuantity, TUnit> : Quantity 
                                            where TQuantity : IQuantity
                                            where TUnit : IUnit<TUnit>, IUnitMetadata<TUnit>
                                       {
                                           public Quantity(string name, int parsePriority = 0) : base(name, parsePriority)
                                           {
                                           }
                                       
                                           /// <summary>
                                           /// Creates a quantity with the specified value and unit.   
                                           /// </summary>
                                           /// <typeparam name="TValue">The type of the quantity value.</typeparam>
                                           /// <param name="value">The value of the quantity.</param>
                                           /// <param name="unit">The unit of the quantity.</param>
                                           /// <returns>A quantity with the specified value and unit.</returns>
                                           public override IQuantity<TValue> Create<TValue>(TValue value, IUnit unit)
                                           {
                                               return TQuantity.Create(value, unit);
                                           }

                                           /// <summary>
                                           /// Gets a list of all units for this quantity
                                           /// </summary>
                                           public override IEnumerable<IUnit> EnumerateUnits()
                                           {
                                               return TQuantity.EnumerateUnits();
                                           }

                                           /// <inheritdoc/>
                                           public override bool TryParseUnit(string s, IFormatProvider? provider, [NotNullWhen(true)] out IUnit? unit)
                                           {
                                               return TQuantity.TryParseUnit(s, provider, out unit);
                                           }

                                           /// <inheritdoc/>
                                           public override bool TryParse<TValue>(string s, IFormatProvider? provider, [NotNullWhen(true)] out IQuantity<TValue>? quantity)
                                           {
                                               return TQuantity.TryParse(s, provider, out quantity);
                                           }

                                           /// <inheritdoc/>
                                           public override bool TryParseUnit(string s, IFormatProvider? provider, ParsingOptions? options, [NotNullWhen(true)] out IUnit? unit)
                                           {
                                               if (TUnit.TryParse(s, provider, options, out var parsed))
                                               {
                                                   unit = parsed;
                                                   return true;
                                               }

                                               unit = null;
                                               return false;
                                           }

                                           /// <inheritdoc/>
                                           public override bool TryParse<TValue>(string s, IFormatProvider? provider, ParsingOptions? options, [NotNullWhen(true)] out IQuantity<TValue>? quantity)
                                           {
                                               if (QuantityHelper.TrySplit(s, provider, out var valuePart, out var unitPart) &&
                                                   TValue.TryParse(valuePart, NumberStyles.Float | NumberStyles.AllowThousands, provider, out TValue value) &&
                                                   TUnit.TryParse(unitPart, provider, options, out var unit))
                                               {
                                                   quantity = TQuantity.Create(value, unit);
                                                   return true;
                                               }

                                               quantity = null;
                                               return false;
                                           }

                                           /// <inheritdoc/>
                                           public override Dimensions GetDimensions()
                                           {
                                               return TUnit.Dimensions;
                                           }
  

                                       }
                              """);


            source.AppendLine("    }");
            source.AppendLine("}");

            return source.ToString();
        }
    }
}
