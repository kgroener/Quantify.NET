using System;
using System.Buffers;
using System.Globalization;
using System.Numerics;
using Quantify.NET.Extensions;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Contracts;

namespace Quantify.NET.Quantities.Base
{
    internal static class QuantityHelper
    {
        public static bool IsSameAs<TQuantity, TValue, TUnit, TDelta, TDeltaUnit>(this TQuantity quantity, TQuantity other)
            where TQuantity : struct, IQuantity<TQuantity, TValue, TUnit, TDelta, TDeltaUnit>
            where TUnit : class, IUnit<TUnit>, IUnitMetadata<TUnit>
            where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
            where TDelta : struct, IQuantity<TDelta, TValue, TDeltaUnit, TDelta, TDeltaUnit>
            where TDeltaUnit : class, IUnit<TDeltaUnit>, IUnitMetadata<TDeltaUnit>
        {
            if (quantity.Unit is null || other.Unit is null)
            {
                return quantity.Unit is null && other.Unit is null && quantity.Value.IsEqualWithinTolerance(other.Value);
            }

            if (TValue.IsNaN(quantity.Value) || TValue.IsNaN(other.Value))
            {
                return false;
            }

            bool isValueInfinity = TValue.IsInfinity(quantity.Value);
            if (isValueInfinity && TValue.IsInfinity(other.Value))
            {
                // Infinities are never equal
                return false;
            }

            if (isValueInfinity)
            {
                // If the current value is infinity, we can't compare it directly.
                // But convering it might lead to a non-infinity value. (e.g. logaritmic scaled units)
                // So we need to compare in the other unit instead
                var convertedSelf = quantity.ConvertTo(other.Unit);

                return convertedSelf.Value.IsEqualWithinTolerance(other.Value);
            }

            var converted = other.ConvertTo(quantity.Unit);
            if (quantity.Value.IsEqualWithinTolerance(converted.Value))
            {
                return true;
            }

            // Non-linear conversions (e.g. logarithmic scaled units) can map tiny relative differences to values near zero,
            // where an ULP based comparison fails. So we also compare in the unit of the other quantity.
            var convertedQuantity = quantity.ConvertTo(other.Unit);
            return convertedQuantity.Value.IsEqualWithinTolerance(other.Value);
        }

        public static string ToString<TQuantity, TValue, TUnit, TDelta, TDeltaUnit>(this TQuantity quantity, string? format, IFormatProvider? formatProvider)
            where TQuantity : struct, IQuantity<TQuantity, TValue, TUnit, TDelta, TDeltaUnit>
            where TUnit : class, IUnit<TUnit>, IUnitMetadata<TUnit>
            where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
            where TDelta : struct, IQuantity<TDelta, TValue, TDeltaUnit, TDelta, TDeltaUnit>
            where TDeltaUnit : class, IUnit<TDeltaUnit>, IUnitMetadata<TDeltaUnit>
        {
            if (format is null or "" or "{V} {U}")
            {
                return FormatValueAndUnitToString(quantity.Value, quantity.Unit, default, default, formatProvider);
            }

            if (!format.Contains('{'))
            {
                // Shorthand: "<valueFormat>|<unitFormat>", e.g. "F2", "F2|af", "|f"
                var separatorIndex = format.IndexOf('|');
                var shortValueFormat = separatorIndex < 0 ? format : format[..separatorIndex];
                var shortUnitFormat = separatorIndex < 0 ? string.Empty : format[(separatorIndex + 1)..];
                return FormatValueAndUnitToString(quantity.Value, quantity.Unit, shortValueFormat, shortUnitFormat, formatProvider);
            }

            string valueFormat = string.Empty;
            string unitFormat = string.Empty;
            var valueFormatMatch = Regexes.ValueRegex.Match(format);
            if (valueFormatMatch.Success)
            {
                valueFormat = valueFormatMatch.Groups["VALUE_FORMAT"].Value;
            }

            var unitFormatMatch = Regexes.UnitRegex.Match(format);
            if (unitFormatMatch.Success)
            {
                unitFormat = unitFormatMatch.Groups["UNIT_FORMAT"].Value;
            }

            var str = Regexes.ValueRegex.Replace(format, quantity.Value.ToString(valueFormat, formatProvider));
            return Regexes.UnitRegex.Replace(str, quantity.Unit.ToString(unitFormat, formatProvider));
        }

        public static bool TryFormat<TQuantity, TValue, TUnit, TDelta, TDeltaUnit>(this TQuantity quantity, Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
            where TQuantity : struct, IQuantity<TQuantity, TValue, TUnit, TDelta, TDeltaUnit>
            where TUnit : class, IUnit<TUnit>, IUnitMetadata<TUnit>
            where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
            where TDelta : struct, IQuantity<TDelta, TValue, TDeltaUnit, TDelta, TDeltaUnit>
            where TDeltaUnit : class, IUnit<TDeltaUnit>, IUnitMetadata<TDeltaUnit>
        {
            if (format.IsEmpty || format.SequenceEqual("{V} {U}"))
            {
                return TryFormatValueAndUnit(quantity.Value, quantity.Unit, destination, out charsWritten, default, default, provider);
            }

            if (format.IndexOf('{') < 0)
            {
                var separatorIndex = format.IndexOf('|');
                var shortValueFormat = separatorIndex < 0 ? format : format[..separatorIndex];
                var shortUnitFormat = separatorIndex < 0 ? [] : format[(separatorIndex + 1)..];
                return TryFormatValueAndUnit(quantity.Value, quantity.Unit, destination, out charsWritten, shortValueFormat, shortUnitFormat, provider);
            }

            var formatted = quantity.ToString<TQuantity, TValue, TUnit, TDelta, TDeltaUnit>(format.ToString(), provider);
            if (formatted.AsSpan().TryCopyTo(destination))
            {
                charsWritten = formatted.Length;
                return true;
            }

            charsWritten = 0;
            return false;
        }

        /// <summary>
        ///     Formats "{value} {unit}" into a single allocated string, avoiding the intermediate
        ///     value/unit string allocations that string interpolation would otherwise require.
        /// </summary>
        private static string FormatValueAndUnitToString<TValue, TUnit>(TValue value, TUnit unit, ReadOnlySpan<char> valueFormat, ReadOnlySpan<char> unitFormat, IFormatProvider? provider)
            where TUnit : class, IUnit<TUnit>, IUnitMetadata<TUnit>
            where TValue : struct, IFloatingPoint<TValue>
        {
            Span<char> buffer = stackalloc char[64];
            if (TryFormatValueAndUnit(value, unit, buffer, out int charsWritten, valueFormat, unitFormat, provider))
            {
                return new string(buffer[..charsWritten]);
            }

            var rented = ArrayPool<char>.Shared.Rent(256);
            try
            {
                while (!TryFormatValueAndUnit(value, unit, rented, out charsWritten, valueFormat, unitFormat, provider))
                {
                    ArrayPool<char>.Shared.Return(rented);
                    rented = ArrayPool<char>.Shared.Rent(rented.Length * 2);
                }

                return new string(rented, 0, charsWritten);
            }
            finally
            {
                ArrayPool<char>.Shared.Return(rented);
            }
        }

        private static bool TryFormatValueAndUnit<TValue, TUnit>(TValue value, TUnit unit, Span<char> destination, out int charsWritten, ReadOnlySpan<char> valueFormat, ReadOnlySpan<char> unitFormat, IFormatProvider? provider)
            where TUnit : class, IUnit<TUnit>, IUnitMetadata<TUnit>
            where TValue : struct, IFloatingPoint<TValue>
        {
            charsWritten = 0;
            if (!value.TryFormat(destination, out int valueWritten, valueFormat, provider) || valueWritten >= destination.Length)
            {
                return false;
            }

            // The full name (e.g. "2 to 1") is always separated, only the abbreviation can be attached to the value (e.g. "2:1")
            int unitStart = valueWritten;
            if (!unit.OmitValueSeparator || UnitFormatter.IsNameFormat(unitFormat))
            {
                destination[unitStart++] = ' ';
            }

            if (!unit.TryFormat(destination[unitStart..], out int unitWritten, unitFormat, provider))
            {
                return false;
            }

            charsWritten = unitStart + unitWritten;
            return true;
        }

        public static TQuantity Parse<TQuantity, TValue, TUnit, TDelta, TDeltaUnit>(string s, IFormatProvider? provider)
            where TQuantity : struct, IQuantity<TQuantity, TValue, TUnit, TDelta, TDeltaUnit>
            where TUnit : class, IUnit<TUnit>, IUnitMetadata<TUnit>
            where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
            where TDelta : struct, IQuantity<TDelta, TValue, TDeltaUnit, TDelta, TDeltaUnit>
            where TDeltaUnit : class, IUnit<TDeltaUnit>, IUnitMetadata<TDeltaUnit>
        {
            ArgumentNullException.ThrowIfNull(s);
            return Parse<TQuantity, TValue, TUnit, TDelta, TDeltaUnit>(s.AsSpan(), provider);
        }

        public static TQuantity Parse<TQuantity, TValue, TUnit, TDelta, TDeltaUnit>(ReadOnlySpan<char> s, IFormatProvider? provider)
            where TQuantity : struct, IQuantity<TQuantity, TValue, TUnit, TDelta, TDeltaUnit>
            where TUnit : class, IUnit<TUnit>, IUnitMetadata<TUnit>
            where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
            where TDelta : struct, IQuantity<TDelta, TValue, TDeltaUnit, TDelta, TDeltaUnit>
            where TDeltaUnit : class, IUnit<TDeltaUnit>, IUnitMetadata<TDeltaUnit>
        {
            if (!TryParse<TQuantity, TValue, TUnit, TDelta, TDeltaUnit>(s, provider, out var result))
            {
                throw new ArgumentException($"'{s}' is not recognized as a valid quantity of {typeof(TQuantity)}");
            }

            return result;
        }

        public static bool TryParse<TQuantity, TValue, TUnit, TDelta, TDeltaUnit>(string? s, IFormatProvider? provider, out TQuantity result)
            where TQuantity : struct, IQuantity<TQuantity, TValue, TUnit, TDelta, TDeltaUnit>
            where TUnit : class, IUnit<TUnit>, IUnitMetadata<TUnit>
            where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
            where TDelta : struct, IQuantity<TDelta, TValue, TDeltaUnit, TDelta, TDeltaUnit>
            where TDeltaUnit : class, IUnit<TDeltaUnit>, IUnitMetadata<TDeltaUnit>
        {
            return TryParse<TQuantity, TValue, TUnit, TDelta, TDeltaUnit>(s.AsSpan(), provider, out result);
        }

        public static bool TryParse<TQuantity, TValue, TUnit, TDelta, TDeltaUnit>(ReadOnlySpan<char> s, IFormatProvider? provider, out TQuantity result)
            where TQuantity : struct, IQuantity<TQuantity, TValue, TUnit, TDelta, TDeltaUnit>
            where TUnit : class, IUnit<TUnit>, IUnitMetadata<TUnit>
            where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
            where TDelta : struct, IQuantity<TDelta, TValue, TDeltaUnit, TDelta, TDeltaUnit>
            where TDeltaUnit : class, IUnit<TDeltaUnit>, IUnitMetadata<TDeltaUnit>
        {
            if (!TrySplit(s, provider, out var valuePart, out var unitPart) ||
                !TValue.TryParse(valuePart, NumberStyles.Float | NumberStyles.AllowThousands, provider, out TValue value) ||
                !TUnit.TryParse(unitPart, provider, out var unit))
            {
                result = default;
                return false;
            }

            result = TQuantity.Of(value, unit);
            return true;
        }

        /// <summary>
        /// Splits the string representation of a quantity (e.g. <c>12.5 m³</c>) into its value and its (non-empty) unit part.
        /// </summary>
        public static bool TrySplit(ReadOnlySpan<char> s, IFormatProvider? provider, out ReadOnlySpan<char> valuePart, out ReadOnlySpan<char> unitPart)
        {
            var span = s.Trim();
            valuePart = default;
            unitPart = default;
            if (span.IsEmpty)
            {
                return false;
            }

            var nfi = NumberFormatInfo.GetInstance(provider);

            int i = 0;

            if (span.StartsWith(nfi.NegativeSign, StringComparison.Ordinal))
            {
                i += nfi.NegativeSign.Length;
            }
            else if (span.StartsWith(nfi.PositiveSign, StringComparison.Ordinal))
            {
                i += nfi.PositiveSign.Length;
            }

            if (i >= span.Length || !char.IsDigit(span[i]))
            {
                return false;
            }

            while (i < span.Length && (char.IsDigit(span[i]) || span[i] == '.' || span[i] == ','))
            {
                i++;
            }

            if (i < span.Length && (span[i] == 'e' || span[i] == 'E'))
            {
                int j = i + 1;
                if (j < span.Length && (span[j] == '+' || span[j] == '-'))
                {
                    j++;
                }

                if (j < span.Length && char.IsDigit(span[j]))
                {
                    while (j < span.Length && char.IsDigit(span[j]))
                    {
                        j++;
                    }

                    i = j;
                }
            }

            if (span[i..].Trim().IsEmpty)
            {
                return false;
            }

            valuePart = span[..i];
            unitPart = span[i..];
            return true;
        }

        /// <summary>
        /// Determines whether the input matches the (canonical) abbreviation, accepting a '.' in the input for a '·' separator.
        /// </summary>
        public static bool AbbreviationEquals(ReadOnlySpan<char> s, string abbreviation)
        {
            if (s.Length != abbreviation.Length)
            {
                return false;
            }

            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] != abbreviation[i] && !(s[i] == '.' && abbreviation[i] == UnitFormatter.Separator))
                {
                    return false;
                }
            }

            return true;
        }


        public static T[] GetDeclaredUnits<T>() where T : IUnitMetadata<T>
        {
            return T.GetDeclaredUnits();
        }

    }
}
