using System;
using System.Collections.Generic;
using System.Globalization;

namespace UnitConversionExample.Wpf
{
    /// <summary>
    /// Result of comparing a formatted value against a reference value.
    /// </summary>
    /// <param name="IsComparable">Whether both texts could be interpreted as decimal numbers.</param>
    /// <param name="IsExact">Whether the value is exactly equal to the reference.</param>
    /// <param name="AgreeingDigits">Number of significant digits for which the value, rounded to that many digits, equals the rounded reference.</param>
    /// <param name="HighlightStart">Start index in the value text of the digits that no longer agree with the reference.</param>
    /// <param name="HighlightLength">Length of the non-agreeing part of the value text (0 when every shown digit agrees).</param>
    internal readonly record struct PrecisionResult(bool IsComparable, bool IsExact, int AgreeingDigits, int HighlightStart, int HighlightLength);

    /// <summary>
    /// Compares decimal number texts (as produced by the "G" or "E" formats with the invariant culture) digit by digit.
    /// </summary>
    internal static class DigitPrecision
    {
        public static PrecisionResult Compare(string value, string reference)
        {
            if (!TryParse(value, out var v) || !TryParse(reference, out var r))
            {
                return new PrecisionResult(false, false, 0, 0, value.Length);
            }

            if (v.IsZero || r.IsZero)
            {
                bool bothZero = v.IsZero && r.IsZero;
                return new PrecisionResult(true, bothZero, 0, 0, bothZero ? 0 : value.Length);
            }

            bool isExact = v.Negative == r.Negative && v.Exponent == r.Exponent && v.Digits.TrimEnd('0') == r.Digits.TrimEnd('0');

            int agreeing = 0;
            if (v.Negative == r.Negative)
            {
                while (agreeing < v.Digits.Length && RoundedEquals(v, r, agreeing + 1))
                {
                    agreeing++;
                }
            }

            if (agreeing == 0)
            {
                return new PrecisionResult(true, isExact, 0, 0, value.Length);
            }

            if (agreeing >= v.Digits.Length)
            {
                return new PrecisionResult(true, isExact, agreeing, value.Length, 0);
            }

            int start = v.DigitIndices[agreeing];
            return new PrecisionResult(true, isExact, agreeing, start, v.MantissaEnd - start);
        }

        private static bool RoundedEquals(ParsedNumber a, ParsedNumber b, int significantDigits)
        {
            var (aDigits, aExponent) = Round(a, significantDigits);
            var (bDigits, bExponent) = Round(b, significantDigits);
            return aExponent == bExponent && aDigits == bDigits;
        }

        private static (string Digits, int Exponent) Round(ParsedNumber number, int significantDigits)
        {
            string padded = number.Digits.Length > significantDigits ? number.Digits : number.Digits.PadRight(significantDigits + 1, '0');
            char[] digits = padded.ToCharArray(0, significantDigits);
            int exponent = number.Exponent;

            if (padded[significantDigits] >= '5')
            {
                int i = digits.Length - 1;
                for (; i >= 0 && digits[i] == '9'; i--)
                {
                    digits[i] = '0';
                }

                if (i >= 0)
                {
                    digits[i]++;
                }
                else
                {
                    digits[0] = '1';
                    exponent++;
                }
            }

            return (new string(digits), exponent);
        }

        /// <param name="Digits">Significant digits, without leading zeros.</param>
        /// <param name="Exponent">Decimal exponent of the first significant digit.</param>
        /// <param name="DigitIndices">Index in the source text of each significant digit.</param>
        /// <param name="MantissaEnd">Index in the source text where the mantissa ends (start of the exponent part, or the text length).</param>
        private sealed record ParsedNumber(bool Negative, string Digits, int Exponent, int[] DigitIndices, int MantissaEnd)
        {
            public bool IsZero => Digits.Length == 0;
        }

        private static bool TryParse(string text, out ParsedNumber number)
        {
            number = null!;
            int i = 0;
            bool negative = false;

            if (i < text.Length && (text[i] == '-' || text[i] == '+'))
            {
                negative = text[i] == '-';
                i++;
            }

            var digitIndices = new List<int>();
            int integerDigits = 0;
            bool seenPoint = false;

            for (; i < text.Length && text[i] is not ('e' or 'E'); i++)
            {
                if (char.IsAsciiDigit(text[i]))
                {
                    digitIndices.Add(i);
                    if (!seenPoint)
                    {
                        integerDigits++;
                    }
                }
                else if (text[i] == '.' && !seenPoint)
                {
                    seenPoint = true;
                }
                else
                {
                    return false;
                }
            }

            if (digitIndices.Count == 0)
            {
                return false;
            }

            int mantissaEnd = i;
            int exponent = 0;
            if (i < text.Length && !int.TryParse(text.AsSpan(i + 1), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out exponent))
            {
                return false;
            }

            int first = digitIndices.FindIndex(index => text[index] != '0');
            if (first < 0)
            {
                number = new ParsedNumber(negative, string.Empty, 0, [], mantissaEnd);
                return true;
            }

            var significant = digitIndices.GetRange(first, digitIndices.Count - first).ToArray();
            var digits = string.Create(significant.Length, (text, significant), static (span, state) =>
            {
                for (int j = 0; j < span.Length; j++)
                {
                    span[j] = state.text[state.significant[j]];
                }
            });

            number = new ParsedNumber(negative, digits, integerDigits - 1 - first + exponent, significant, mantissaEnd);
            return true;
        }
    }
}
