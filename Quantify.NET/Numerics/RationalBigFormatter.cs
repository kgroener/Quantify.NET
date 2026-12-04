using System;
using System.Globalization;
using System.Numerics;
using System.Text;

namespace Quantify.NET.Numerics
{
    /// <summary>
    ///     BigInteger based fallback of <see cref="RationalFormatter"/> for values that do not fit in 252 bits
    /// </summary>
    internal static class RationalBigFormatter
    {
        /// <summary>
        ///     Formats numerator/denominator (denominator > 0) using a standard numeric format string (F, N, E, G or P, with optional precision)
        /// </summary>
        public static string Format(BigInteger numerator, BigInteger denominator, string format, NumberFormatInfo info, int defaultSignificantDigits)
        {
            var specifier = format[0];
            var precision = -1;
            if (format.Length > 1 && (!int.TryParse(format.AsSpan(1), NumberStyles.None, CultureInfo.InvariantCulture, out precision) || precision > 999_999_999))
            {
                throw new FormatException($"Format specifier '{format}' is not supported");
            }

            var negative = numerator.Sign < 0;
            var magnitude = BigInteger.Abs(numerator);

            return char.ToUpperInvariant(specifier) switch
            {
                'F' => Fixed(negative, magnitude, denominator, precision < 0 ? info.NumberDecimalDigits : precision, false, info),
                'N' => Fixed(negative, magnitude, denominator, precision < 0 ? info.NumberDecimalDigits : precision, true, info),
                'P' => Percent(negative, magnitude, denominator, precision < 0 ? info.PercentDecimalDigits : precision, info),
                'E' => Scientific(negative, magnitude, denominator, precision < 0 ? 6 : precision, specifier, info),
                'G' => General(negative, magnitude, denominator, precision <= 0 ? defaultSignificantDigits : precision, specifier == 'g' ? 'e' : 'E', info),
                _ => throw new FormatException($"Format specifier '{format}' is not supported"),
            };
        }

        private static string Fixed(bool negative, BigInteger numerator, BigInteger denominator, int decimals, bool grouping, NumberFormatInfo info)
        {
            var scaled = RoundedScale(numerator, denominator, decimals);
            return Sign(negative && !scaled.IsZero, info) + FixedDigits(scaled, decimals, grouping, info.NumberDecimalSeparator, info);
        }

        private static string Percent(bool negative, BigInteger numerator, BigInteger denominator, int decimals, NumberFormatInfo info)
        {
            var scaled = RoundedScale(numerator * 100, denominator, decimals);
            var number = FixedDigits(scaled, decimals, true, info.PercentDecimalSeparator, info);
            var symbol = info.PercentSymbol;

            if (negative && !scaled.IsZero)
            {
                return info.PercentNegativePattern switch
                {
                    1 => $"{info.NegativeSign}{number}{symbol}",
                    2 => $"{info.NegativeSign}{symbol}{number}",
                    _ => $"{info.NegativeSign}{number} {symbol}",
                };
            }

            return info.PercentPositivePattern switch
            {
                1 => $"{number}{symbol}",
                2 => $"{symbol}{number}",
                3 => $"{symbol} {number}",
                _ => $"{number} {symbol}",
            };
        }

        private static string Scientific(bool negative, BigInteger numerator, BigInteger denominator, int decimals, char exponentSymbol, NumberFormatInfo info)
        {
            var (digits, exponent) = SignificantDigits(numerator, denominator, decimals + 1);

            var builder = new StringBuilder();
            builder.Append(Sign(negative && !numerator.IsZero, info));
            builder.Append(digits[0]);
            if (decimals > 0)
            {
                builder.Append(info.NumberDecimalSeparator).Append(digits, 1, decimals);
            }

            builder.Append(exponentSymbol);
            builder.Append(exponent < 0 ? info.NegativeSign : info.PositiveSign);
            builder.Append(Math.Abs(exponent).ToString("000", CultureInfo.InvariantCulture));
            return builder.ToString();
        }

        private static string General(bool negative, BigInteger numerator, BigInteger denominator, int significantDigits, char exponentSymbol, NumberFormatInfo info)
        {
            if (numerator.IsZero)
            {
                return "0";
            }

            var (digits, exponent) = SignificantDigits(numerator, denominator, significantDigits);
            digits = digits.TrimEnd('0');

            var builder = new StringBuilder();
            builder.Append(Sign(negative, info));

            if (exponent < -5 || exponent >= significantDigits)
            {
                builder.Append(digits[0]);
                if (digits.Length > 1)
                {
                    builder.Append(info.NumberDecimalSeparator).Append(digits, 1, digits.Length - 1);
                }

                builder.Append(exponentSymbol);
                builder.Append(exponent < 0 ? info.NegativeSign : info.PositiveSign);
                builder.Append(Math.Abs(exponent).ToString("00", CultureInfo.InvariantCulture));
            }
            else if (exponent >= 0)
            {
                var integerLength = exponent + 1;
                builder.Append(digits.Length >= integerLength ? digits[..integerLength] : digits.PadRight(integerLength, '0'));
                if (digits.Length > integerLength)
                {
                    builder.Append(info.NumberDecimalSeparator).Append(digits, integerLength, digits.Length - integerLength);
                }
            }
            else
            {
                builder.Append('0').Append(info.NumberDecimalSeparator).Append('0', -exponent - 1).Append(digits);
            }

            return builder.ToString();
        }

        /// <summary>
        ///     Returns exactly <paramref name="count"/> rounded significant digits of numerator/denominator and the decimal exponent of the first digit
        /// </summary>
        private static (string Digits, int Exponent) SignificantDigits(BigInteger numerator, BigInteger denominator, int count)
        {
            if (numerator.IsZero)
            {
                return (new string('0', count), 0);
            }

            var exponent = DecimalExponent(numerator, denominator);
            var scaled = RoundedScale(numerator, denominator, count - 1 - exponent);
            if (scaled >= BigInteger.Pow(10, count))
            {
                exponent++;
                scaled = RoundedScale(numerator, denominator, count - 1 - exponent);
            }

            return (scaled.ToString(CultureInfo.InvariantCulture), exponent);
        }

        /// <summary>
        ///     Returns floor(log10(numerator / denominator)) for positive values
        /// </summary>
        private static int DecimalExponent(BigInteger numerator, BigInteger denominator)
        {
            var exponent = numerator.ToString(CultureInfo.InvariantCulture).Length - denominator.ToString(CultureInfo.InvariantCulture).Length;
            var isBelow = exponent >= 0
                ? numerator < denominator * BigInteger.Pow(10, exponent)
                : numerator * BigInteger.Pow(10, -exponent) < denominator;
            return isBelow ? exponent - 1 : exponent;
        }

        /// <summary>
        ///     Returns round(numerator * 10^power / denominator), rounding midpoints away from zero (non-negative input)
        /// </summary>
        private static BigInteger RoundedScale(BigInteger numerator, BigInteger denominator, int power)
        {
            if (power >= 0)
            {
                numerator *= BigInteger.Pow(10, power);
            }
            else
            {
                denominator *= BigInteger.Pow(10, -power);
            }

            return ((numerator * 2) + denominator) / (denominator * 2);
        }

        private static string FixedDigits(BigInteger scaled, int decimals, bool grouping, string decimalSeparator, NumberFormatInfo info)
        {
            var integerPart = BigInteger.DivRem(scaled, BigInteger.Pow(10, decimals), out var fraction);
            var integer = grouping ? integerPart.ToString("N0", info) : integerPart.ToString(CultureInfo.InvariantCulture);

            if (decimals == 0)
            {
                return integer;
            }

            return integer + decimalSeparator + fraction.ToString(CultureInfo.InvariantCulture).PadLeft(decimals, '0');
        }

        private static string Sign(bool negative, NumberFormatInfo info) => negative ? info.NegativeSign : string.Empty;
    }
}
