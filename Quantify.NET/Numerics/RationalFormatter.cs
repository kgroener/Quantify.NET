using System;
using System.Globalization;
using System.Numerics;

namespace Quantify.NET.Numerics
{
    /// <summary>
    ///     Formats exact fractions as decimal strings with arbitrary precision (no conversion to <see cref="double"/>).
    ///     Fractions whose terms fit in 248 bits are formatted without heap allocations, larger values or very high precisions
    ///     fall back to <see cref="RationalBigFormatter"/>.
    /// </summary>
    internal static class RationalFormatter
    {
        internal const int MaxFastBits = 248;
        private const int MaxFastPrecision = 200;
        private const int DigitBufferLength = MaxFastPrecision + 96;

        /// <summary>
        ///     Writes the exact value as a reduced fraction ("p/q", or "p" for integers)
        /// </summary>
        public static bool TryFormatFraction(bool negative, UInt256 p, UInt256 q, NumberFormatInfo info, Span<char> destination, out int charsWritten)
        {
            var gcd = UInt256.GreatestCommonDivisor(p, q);
            if (!gcd.IsOne && !gcd.IsZero)
            {
                p = UInt256.DivRem(p, gcd, out _);
                q = UInt256.DivRem(q, gcd, out _);
            }

            var writer = new Writer(destination);
            if (negative && !p.IsZero)
            {
                writer.Append(info.NegativeSign);
            }

            writer.Append(p);
            if (!q.IsOne)
            {
                writer.Append('/');
                writer.Append(q);
            }

            charsWritten = writer.Overflow ? 0 : writer.Length;
            return !writer.Overflow;
        }

        /// <summary>
        ///     Formats sign * p/q (q &gt; 0) using a standard numeric format string (F, N, E, G or P, with optional precision)
        /// </summary>
        public static bool TryFormat(bool negative, UInt256 p, UInt256 q, ReadOnlySpan<char> format, NumberFormatInfo info, int defaultSignificantDigits, Span<char> destination, out int charsWritten)
        {
            var writer = new Writer(destination);
            if (!TryFormatFast(negative, p, q, format, info, defaultSignificantDigits, ref writer))
            {
                var numerator = (BigInteger)p;
                var formatted = RationalBigFormatter.Format(negative ? -numerator : numerator, (BigInteger)q, format.ToString(), info, defaultSignificantDigits);
                writer = new Writer(destination);
                writer.Append(formatted);
            }

            charsWritten = writer.Overflow ? 0 : writer.Length;
            return !writer.Overflow;
        }

        private static bool TryFormatFast(bool negative, UInt256 p, UInt256 q, ReadOnlySpan<char> format, NumberFormatInfo info, int defaultSignificantDigits, ref Writer writer)
        {
            if (format.IsEmpty || p.BitLength > MaxFastBits || q.BitLength > MaxFastBits)
            {
                return false;
            }

            var specifier = format[0];
            var precision = -1;
            if (format.Length > 1 && (!int.TryParse(format[1..], NumberStyles.None, CultureInfo.InvariantCulture, out precision) || precision > MaxFastPrecision))
            {
                return false;
            }

            Span<char> digits = stackalloc char[DigitBufferLength];
            switch (char.ToUpperInvariant(specifier))
            {
                case 'F':
                    Fixed(negative, p, q, precision < 0 ? info.NumberDecimalDigits : precision, false, info, digits, ref writer);
                    return true;
                case 'N':
                    Fixed(negative, p, q, precision < 0 ? info.NumberDecimalDigits : precision, true, info, digits, ref writer);
                    return true;
                case 'P':
                    Percent(negative, p * 100UL, q, precision < 0 ? info.PercentDecimalDigits : precision, info, digits, ref writer);
                    return true;
                case 'E':
                    Scientific(negative, p, q, precision < 0 ? 6 : precision, specifier, info, digits, ref writer);
                    return true;
                case 'G':
                    General(negative, p, q, precision <= 0 ? defaultSignificantDigits : precision, specifier == 'g' ? 'e' : 'E', info, digits, ref writer);
                    return true;
                default:
                    return false;
            }
        }

        private static void Fixed(bool negative, UInt256 p, UInt256 q, int decimals, bool grouping, NumberFormatInfo info, scoped Span<char> digits, ref Writer writer)
        {
            var length = FixedDigits(p, q, decimals, digits, out var integerLength);
            if (negative && digits[..length].ContainsAnyExcept('0'))
            {
                writer.Append(info.NegativeSign);
            }

            AppendNumber(ref writer, digits[..length], integerLength, grouping, info.NumberDecimalSeparator, info);
        }

        private static void Percent(bool negative, UInt256 p, UInt256 q, int decimals, NumberFormatInfo info, scoped Span<char> digits, ref Writer writer)
        {
            var length = FixedDigits(p, q, decimals, digits, out var integerLength);
            var number = digits[..length];
            var symbol = info.PercentSymbol;
            var separator = info.PercentDecimalSeparator;

            if (negative && number.ContainsAnyExcept('0'))
            {
                writer.Append(info.NegativeSign);
                switch (info.PercentNegativePattern)
                {
                    case 1:
                        AppendNumber(ref writer, number, integerLength, true, separator, info);
                        writer.Append(symbol);
                        break;
                    case 2:
                        writer.Append(symbol);
                        AppendNumber(ref writer, number, integerLength, true, separator, info);
                        break;
                    default:
                        AppendNumber(ref writer, number, integerLength, true, separator, info);
                        writer.Append(' ');
                        writer.Append(symbol);
                        break;
                }

                return;
            }

            switch (info.PercentPositivePattern)
            {
                case 1:
                    AppendNumber(ref writer, number, integerLength, true, separator, info);
                    writer.Append(symbol);
                    break;
                case 2:
                    writer.Append(symbol);
                    AppendNumber(ref writer, number, integerLength, true, separator, info);
                    break;
                case 3:
                    writer.Append(symbol);
                    writer.Append(' ');
                    AppendNumber(ref writer, number, integerLength, true, separator, info);
                    break;
                default:
                    AppendNumber(ref writer, number, integerLength, true, separator, info);
                    writer.Append(' ');
                    writer.Append(symbol);
                    break;
            }
        }

        private static void Scientific(bool negative, UInt256 p, UInt256 q, int decimals, char exponentSymbol, NumberFormatInfo info, scoped Span<char> digits, ref Writer writer)
        {
            var length = SignificantDigits(p, q, decimals + 1, digits, out var exponent);

            if (negative && !p.IsZero)
            {
                writer.Append(info.NegativeSign);
            }

            writer.Append(digits[0]);
            if (decimals > 0)
            {
                writer.Append(info.NumberDecimalSeparator);
                writer.Append(digits[1..length]);
            }

            writer.Append(exponentSymbol);
            writer.Append(exponent < 0 ? info.NegativeSign : info.PositiveSign);
            writer.Append(Math.Abs(exponent), "000");
        }

        private static void General(bool negative, UInt256 p, UInt256 q, int significantDigits, char exponentSymbol, NumberFormatInfo info, scoped Span<char> digits, ref Writer writer)
        {
            if (p.IsZero)
            {
                writer.Append('0');
                return;
            }

            var length = SignificantDigits(p, q, significantDigits, digits, out var exponent);
            var trimmed = digits[..length].TrimEnd('0');

            if (negative)
            {
                writer.Append(info.NegativeSign);
            }

            if (exponent < -5 || exponent >= significantDigits)
            {
                writer.Append(trimmed[0]);
                if (trimmed.Length > 1)
                {
                    writer.Append(info.NumberDecimalSeparator);
                    writer.Append(trimmed[1..]);
                }

                writer.Append(exponentSymbol);
                writer.Append(exponent < 0 ? info.NegativeSign : info.PositiveSign);
                writer.Append(Math.Abs(exponent), "00");
            }
            else if (exponent >= 0)
            {
                var integerLength = exponent + 1;
                if (trimmed.Length >= integerLength)
                {
                    writer.Append(trimmed[..integerLength]);
                    if (trimmed.Length > integerLength)
                    {
                        writer.Append(info.NumberDecimalSeparator);
                        writer.Append(trimmed[integerLength..]);
                    }
                }
                else
                {
                    writer.Append(trimmed);
                    writer.Append('0', integerLength - trimmed.Length);
                }
            }
            else
            {
                writer.Append('0');
                writer.Append(info.NumberDecimalSeparator);
                writer.Append('0', -exponent - 1);
                writer.Append(trimmed);
            }
        }

        /// <summary>
        ///     Writes the digits of round(p/q * 10^decimals) (midpoints away from zero) and returns their count
        /// </summary>
        private static int FixedDigits(UInt256 p, UInt256 q, int decimals, Span<char> digits, out int integerLength)
        {
            var integer = UInt256.DivRem(p, q, out var remainder);
            integerLength = integer.DigitCount();
            integer.WriteDigits(digits[..integerLength]);

            var length = integerLength;
            for (var i = 0; i < decimals; i++)
            {
                digits[length++] = NextDigit(ref remainder, q);
            }

            if (NextDigit(ref remainder, q) >= '5' && RoundUp(digits[..length]))
            {
                digits[..length].CopyTo(digits[1..]);
                digits[0] = '1';
                length++;
                integerLength++;
            }

            return length;
        }

        /// <summary>
        ///     Writes exactly <paramref name="count"/> rounded significant digits of p/q and returns the decimal exponent of the first digit
        /// </summary>
        private static int SignificantDigits(UInt256 p, UInt256 q, int count, Span<char> digits, out int exponent)
        {
            if (p.IsZero)
            {
                digits[..count].Fill('0');
                exponent = 0;
                return count;
            }

            var integer = UInt256.DivRem(p, q, out var remainder);
            int length;
            char next;

            if (!integer.IsZero)
            {
                var integerLength = integer.DigitCount();
                integer.WriteDigits(digits[..integerLength]);
                exponent = integerLength - 1;

                if (integerLength > count)
                {
                    length = count;
                    next = digits[count];
                }
                else
                {
                    length = integerLength;
                    while (length < count)
                    {
                        digits[length++] = NextDigit(ref remainder, q);
                    }

                    next = NextDigit(ref remainder, q);
                }
            }
            else
            {
                exponent = -1;
                char digit;
                while ((digit = NextDigit(ref remainder, q)) == '0')
                {
                    exponent--;
                }

                digits[0] = digit;
                length = 1;
                while (length < count)
                {
                    digits[length++] = NextDigit(ref remainder, q);
                }

                next = NextDigit(ref remainder, q);
            }

            if (next >= '5' && RoundUp(digits[..length]))
            {
                digits[0] = '1';
                exponent++;
            }

            return length;
        }

        private static char NextDigit(ref UInt256 remainder, UInt256 q)
        {
            remainder *= 10UL;
            var digit = UInt256.DivRem(remainder, q, out remainder);
            return (char)('0' + (int)digit.Lo);
        }

        /// <summary>
        ///     Increments the decimal digits, returns true when the carry overflows (all digits were 9 and are now 0)
        /// </summary>
        private static bool RoundUp(Span<char> digits)
        {
            for (var i = digits.Length - 1; i >= 0; i--)
            {
                if (digits[i] != '9')
                {
                    digits[i]++;
                    return false;
                }

                digits[i] = '0';
            }

            return true;
        }

        private static void AppendNumber(ref Writer writer, scoped ReadOnlySpan<char> digits, int integerLength, bool grouping, string decimalSeparator, NumberFormatInfo info)
        {
            var integer = digits[..integerLength];
            if (grouping)
            {
                AppendGrouped(ref writer, integer, info);
            }
            else
            {
                writer.Append(integer);
            }

            if (digits.Length > integerLength)
            {
                writer.Append(decimalSeparator);
                writer.Append(digits[integerLength..]);
            }
        }

        private static void AppendGrouped(ref Writer writer, scoped ReadOnlySpan<char> integer, NumberFormatInfo info)
        {
            var sizes = info.NumberGroupSizes;
            Span<int> groups = stackalloc int[integer.Length];
            var groupCount = 0;
            var remaining = integer.Length;
            var sizeIndex = 0;

            while (remaining > 0)
            {
                var size = sizes.Length == 0 ? 0 : sizes[sizeIndex];
                if (size <= 0 || size >= remaining)
                {
                    groups[groupCount++] = remaining;
                    break;
                }

                groups[groupCount++] = size;
                remaining -= size;
                if (sizeIndex < sizes.Length - 1)
                {
                    sizeIndex++;
                }
            }

            var position = 0;
            for (var i = groupCount - 1; i >= 0; i--)
            {
                writer.Append(integer.Slice(position, groups[i]));
                position += groups[i];
                if (i > 0)
                {
                    writer.Append(info.NumberGroupSeparator);
                }
            }
        }

        private ref struct Writer
        {
            private readonly Span<char> _buffer;

            public Writer(Span<char> buffer)
            {
                _buffer = buffer;
                Length = 0;
                Overflow = false;
            }

            public int Length { get; private set; }

            public bool Overflow { get; private set; }

            public void Append(char value)
            {
                if (Length < _buffer.Length)
                {
                    _buffer[Length++] = value;
                }
                else
                {
                    Overflow = true;
                }
            }

            public void Append(char value, int count)
            {
                for (var i = 0; i < count; i++)
                {
                    Append(value);
                }
            }

            public void Append(scoped ReadOnlySpan<char> value)
            {
                if (value.TryCopyTo(_buffer[Length..]))
                {
                    Length += value.Length;
                }
                else
                {
                    Overflow = true;
                }
            }

            public void Append(int value, string format)
            {
                if (value.TryFormat(_buffer[Length..], out var written, format, CultureInfo.InvariantCulture))
                {
                    Length += written;
                }
                else
                {
                    Overflow = true;
                }
            }

            public void Append(UInt256 value)
            {
                var count = value.DigitCount();
                if (Length + count <= _buffer.Length)
                {
                    value.WriteDigits(_buffer.Slice(Length, count));
                    Length += count;
                }
                else
                {
                    Overflow = true;
                }
            }
        }
    }
}
