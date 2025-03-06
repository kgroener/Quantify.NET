using System.Text;
using Quantify.NET.SourceGenerator.Models;

namespace Quantify.NET.SourceGenerator.Source
{
    internal class Sources
    {
        private const string QuantitySource = @"
#nullable enable

using Quantify.NET.Extensions;
using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Values;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace #{NAMESPACE}#
{
    public readonly partial struct #{QUANTITY_NAME}#
    {
        [SetsRequiredMembers]
        public #{QUANTITY_NAME}#()
        {
            Value = default;
            Unit = #{QUANTITY_UNIT}#.SIBaseUnit;
        }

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

        /// <inheritdoc />
        public static #{QUANTITY_NAME}# Create(#{QUANTITY_VALUE}# value, #{QUANTITY_UNIT}# unit)
        {
            return new #{QUANTITY_NAME}#(value, unit);
        }

        /// <inheritdoc />
        public #{QUANTITY_NAME}# ConvertTo(#{QUANTITY_UNIT}# unit)
        {
            return Create(Unit.Convert(Value, unit), unit);
        }

        /// <inheritdoc />
        public #{QUANTITY_NAME}# ConvertToBaseUnit()
        {
            return Create(Unit.Convert(Value, #{QUANTITY_UNIT}#.SIBaseUnit), #{QUANTITY_UNIT}#.SIBaseUnit);
        }

        /// <inheritdoc />
        public int CompareTo(#{QUANTITY_NAME}# other)
        {
            var converted = other.ConvertTo(Unit);

            bool isAlmostEqual = Value.IsEqualWithinTolerance(converted.Value);
            return isAlmostEqual ? 0 : Value.CompareTo(converted.Value);
        }

        /// <inheritdoc />
        public bool IsSameAs(#{QUANTITY_NAME}# other)
        {
            return this.IsSameAs<#{QUANTITY_NAME}#, #{QUANTITY_VALUE}#, #{QUANTITY_UNIT}#, #{QUANTITY_DELTA}#, #{QUANTITY_DELTA_UNIT}#>(other);
        }

        /// <inheritdoc />
        public bool Equals(#{QUANTITY_NAME}# other)
        {
            return Value.IsEqualWithinTolerance(other.Value) && Unit.Equals(other.Unit);
        }

        /// <inheritdoc />
        public override bool Equals(object? obj)
        {
            if (obj is #{QUANTITY_NAME}# q)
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
        public string ToString(string format)
        {
            return this.ToString<#{QUANTITY_NAME}#, #{QUANTITY_VALUE}#, #{QUANTITY_UNIT}#, #{QUANTITY_DELTA}#, #{QUANTITY_DELTA_UNIT}#>(format, null);
        }

        /// <inheritdoc />
        public string ToString(CultureInfo culture)
        {
            return this.ToString<#{QUANTITY_NAME}#, #{QUANTITY_VALUE}#, #{QUANTITY_UNIT}#, #{QUANTITY_DELTA}#, #{QUANTITY_DELTA_UNIT}#>(null, culture);
        }

        /// <inheritdoc />
        public string ToString(string format, CultureInfo culture)
        {
            return this.ToString<#{QUANTITY_NAME}#, #{QUANTITY_VALUE}#, #{QUANTITY_UNIT}#, #{QUANTITY_DELTA}#, #{QUANTITY_DELTA_UNIT}#>(format, culture);
        }

        /// <inheritdoc />
        public string ToString(string? format, IFormatProvider? formatProvider)
        {
            return this.ToString<#{QUANTITY_NAME}#, #{QUANTITY_VALUE}#, #{QUANTITY_UNIT}#, #{QUANTITY_DELTA}#, #{QUANTITY_DELTA_UNIT}#>(format, formatProvider);
        }

        /// <inheritdoc />
        public static #{QUANTITY_NAME}# Parse(string s)
        {
            return QuantityHelper.Parse<#{QUANTITY_NAME}#, #{QUANTITY_VALUE}#, #{QUANTITY_UNIT}#, #{QUANTITY_DELTA}#, #{QUANTITY_DELTA_UNIT}#>(s, null);
        }

        /// <inheritdoc />
        public static #{QUANTITY_NAME}# Parse(string s, CultureInfo culture)
        {
            return QuantityHelper.Parse<#{QUANTITY_NAME}#, #{QUANTITY_VALUE}#, #{QUANTITY_UNIT}#, #{QUANTITY_DELTA}#, #{QUANTITY_DELTA_UNIT}#>(s, culture);
        }

        /// <inheritdoc />
        public static #{QUANTITY_NAME}# Parse(string s, IFormatProvider? provider)
        {
            return QuantityHelper.Parse<#{QUANTITY_NAME}#, #{QUANTITY_VALUE}#, #{QUANTITY_UNIT}#, #{QUANTITY_DELTA}#, #{QUANTITY_DELTA_UNIT}#>(s, provider);
        }

        /// <inheritdoc />
        public static bool TryParse([NotNullWhen(true)] string? s, [MaybeNullWhen(false)] out #{QUANTITY_NAME}# result)
        {
            return QuantityHelper.TryParse<#{QUANTITY_NAME}#, #{QUANTITY_VALUE}#, #{QUANTITY_UNIT}#, #{QUANTITY_DELTA}#, #{QUANTITY_DELTA_UNIT}#>(s, null, out result);
        }

        /// <inheritdoc />
        public static bool TryParse([NotNullWhen(true)] string? s, CultureInfo culture, [MaybeNullWhen(false)] out #{QUANTITY_NAME}# result)
        {
            return QuantityHelper.TryParse<#{QUANTITY_NAME}#, #{QUANTITY_VALUE}#, #{QUANTITY_UNIT}#, #{QUANTITY_DELTA}#, #{QUANTITY_DELTA_UNIT}#>(s, culture, out result);
        }

        /// <inheritdoc />
        public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, [MaybeNullWhen(false)] out #{QUANTITY_NAME}# result)
        {
            return QuantityHelper.TryParse<#{QUANTITY_NAME}#, #{QUANTITY_VALUE}#, #{QUANTITY_UNIT}#, #{QUANTITY_DELTA}#, #{QUANTITY_DELTA_UNIT}#>(s, provider, out result);
        }

        /// <inheritdoc />
        public static bool operator ==(#{QUANTITY_NAME}# left, #{QUANTITY_NAME}# right)
        {
            return left.IsSameAs(right);
        }

        /// <inheritdoc />
        public static bool operator !=(#{QUANTITY_NAME}# left, #{QUANTITY_NAME}# right)
        {
            return !left.IsSameAs(right);
        }

        /// <inheritdoc />
        public static bool operator <(#{QUANTITY_NAME}# left, #{QUANTITY_NAME}# right)
        {
            return left.CompareTo(right) < 0;
        }

        /// <inheritdoc />
        public static bool operator >(#{QUANTITY_NAME}# left, #{QUANTITY_NAME}# right)
        {
            return left.CompareTo(right) > 0;
        }

        /// <inheritdoc />
        public static bool operator <=(#{QUANTITY_NAME}# left, #{QUANTITY_NAME}# right)
        {
            return left.CompareTo(right) <= 0;
        }

        /// <inheritdoc />
        public static bool operator >=(#{QUANTITY_NAME}# left, #{QUANTITY_NAME}# right)
        {
            return left.CompareTo(right) >= 0;
        }

        /// <inheritdoc />
        public static #{QUANTITY_NAME}# operator *(#{QUANTITY_NAME}# left, #{QUANTITY_VALUE}# right)
        {
            return new #{QUANTITY_NAME}#(left.Value * right, left.Unit);
        }

        /// <inheritdoc />
        public static #{QUANTITY_NAME}# operator /(#{QUANTITY_NAME}# left, #{QUANTITY_VALUE}# right)
        {
            return new #{QUANTITY_NAME}#(left.Value / right, left.Unit);
        }

        /// <inheritdoc />
        public static Ratio<#{QUANTITY_NAME}#, #{QUANTITY_VALUE}#> operator /(#{QUANTITY_NAME}# left, #{QUANTITY_NAME}# right)
        {
            return new Ratio<#{QUANTITY_NAME}#, #{QUANTITY_VALUE}#>(left.Value / right.ConvertTo(left.Unit).Value);
        }

        /// <inheritdoc />
        public static #{QUANTITY_NAME}# operator +(#{QUANTITY_NAME}# left, #{QUANTITY_DELTA}# right)
        {
            var delta = right.ConvertTo(left.Unit.AsDelta<#{QUANTITY_DELTA_UNIT}#>());

            return new #{QUANTITY_NAME}#(left.Value + delta.Value, left.Unit);
        }

        /// <inheritdoc />
        public static #{QUANTITY_NAME}# operator -(#{QUANTITY_NAME}# left, #{QUANTITY_DELTA}# right)
        {
            var delta = right.ConvertTo(left.Unit.AsDelta<#{QUANTITY_DELTA_UNIT}#>());

            return new #{QUANTITY_NAME}#(left.Value - delta.Value, left.Unit);
        }

        /// <inheritdoc />
        public static explicit operator #{QUANTITY_VALUE}#(#{QUANTITY_NAME}# self)
        {
            return self.Value;
        }
    }
}
";

        private const string MarkerAttribute = @"
namespace Quantify.NET.Attributes
{
    [System.AttributeUsage(System.AttributeTargets.Class | System.AttributeTargets.Struct)]
    public class GeneratedQuantityAttribute : System.Attribute
    {
    }
}
";

        public static string GetMarkerAttributeSource()
        {
            return MarkerAttribute;
        }

        public static string GetQuantitySource(QuantityToGenerate quantity)
        {
            var builder = new StringBuilder(QuantitySource);
            var source = builder
                .Replace("#{NAMESPACE}#", quantity.Namespace!)
                .Replace("#{QUANTITY_NAME}#", quantity.Name!)
                .Replace("#{QUANTITY_VALUE}#", quantity.TValue!)
                .Replace("#{QUANTITY_UNIT}#", quantity.TUnit!)
                .Replace("#{QUANTITY_DELTA}#", quantity.TDelta!)
                .Replace("#{QUANTITY_DELTA_UNIT}#", quantity.TDeltaUnit!)
                .ToString();

            return source;
        }
    }
}
