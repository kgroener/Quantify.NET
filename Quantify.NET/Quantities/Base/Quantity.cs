using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.RegularExpressions;
using Quantify.NET.Contracts;

namespace Quantify.NET.Quantities.Base
{
    public abstract class Quantity<TSelf, TUnit> : IQuantity<TSelf, TUnit>, IParsable<TSelf>
        where TSelf : Quantity<TSelf, TUnit>,
                      IQuantityMetadata<TSelf, TUnit>
        where TUnit : IUnit<TUnit, TSelf>,
                      IUnitMetadata<TUnit>
    {
        protected Quantity(double value, TUnit unit)
        {
            Value = value;
            Unit = unit;
        }

        /// <inheritdoc />
        public double Value { get; set; }

        /// <inheritdoc />
        public TUnit Unit { get; set; }

        /// <inheritdoc />
        string IQuantity.Unit
        {
            get => Unit.Abbreviation;
            set => Unit = TUnit.Parse(value, null);
        }

        /// <inheritdoc />
        public bool Equals(TSelf other)
        {
            if (other is null)
            {
                return false;
            }

            return Value.Equals(other.Value) && Unit.Equals(other.Unit);
        }

        /// <summary>
        ///     V{0.0} U{}
        /// </summary>
        /// <param name="format"></param>
        /// <param name="formatProvider"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public string ToString(string format, IFormatProvider formatProvider)
        {
            string valueFormat = format;
            string unitFormat = format;
            var valueFormatMatch = Regex.Match(format, @"[vV](\{(?<VALUE_FORMAT>.+)\})?");
            if (valueFormatMatch.Success)
            {
                valueFormat = valueFormatMatch.Groups["VALUE_FORMAT"].Value;
            }

            var unitFormatMatch = Regex.Match(format, @"(?<TYPE>[uU])(\{(?<UNIT_FORMAT>.+)\})?");
            if (unitFormatMatch.Success)
            {
                unitFormat = $"{unitFormatMatch.Groups["TYPE"].Value}{unitFormatMatch.Groups["UNIT_FORMAT"].Value}";
            }

            return $"{Value.ToString(valueFormat, formatProvider)} {Unit.ToString(unitFormat, formatProvider)}";
        }

        protected static TSelf ParseInternal(string s, IFormatProvider provider)
        {
            if (!TryParseInternal(s, provider, out TSelf result))
            {
                throw new ArgumentException($"'{s}' is not recognized as a valid quantity of {typeof(TSelf)}");
            }

            return result;
        }

        protected static bool TryParseInternal(string s, IFormatProvider provider, [MaybeNullWhen(false)] out TSelf result)
        {
            s = s?.Trim();

            if (s is null || s.Length == 0)
            {
                result = null;
                return false;
            }

            if (!char.IsDigit(s[0]))
            {
                result = null;
                return false;
            }

            var frmt = provider as CultureInfo ?? CultureInfo.CurrentCulture;

            int i = 1;
            double value = 0;
            while (i < s.Length)
            {
                if (char.IsWhiteSpace(s[i-1]) || !double.TryParse(s.Substring(0, i), provider, out var v))
                {
                    i--;
                    break;
                }

                value = v;
                i++;
            }

            if (!TUnit.TryParse(s.Substring(i), provider, out var unit))
            {
                result = null;
                return false;
            }

            result = TSelf.Create(value, unit);
            return true;
        }

        public static TSelf Parse(string s)
        {
            return Parse(s, null);
        }

        public static TSelf Parse(string s, IFormatProvider provider)
        {
            return ParseInternal(s, provider);
        }

        public static bool TryParse([NotNullWhen(true)] string s, [MaybeNullWhen(false)] out TSelf result)
        {
            return TryParse(s, null, out result);
        }

        public static bool TryParse([NotNullWhen(true)] string s, IFormatProvider provider, [MaybeNullWhen(false)] out TSelf result)
        {
            return TryParseInternal(s, provider, out result);
        }

        public static implicit operator double (Quantity<TSelf, TUnit> quantity)
        {
            return quantity.Value;
        }

        public static explicit operator string(Quantity<TSelf, TUnit> quantity)
        {
            return quantity.ToString();
        }
    }
}
