using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.RegularExpressions;
using Quantify.NET.Contracts;
using Quantify.NET.Quantities.Units.Base;

namespace Quantify.NET.Quantities.Base
{
    public abstract partial class Quantity<TSelf, TUnit> : IQuantity<TSelf, TUnit>, IParsable<TSelf>
        where TSelf : Quantity<TSelf, TUnit>,
                      IQuantityMetadata<TSelf, TUnit>
        where TUnit : Unit<TUnit, TSelf>,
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

        /// <summary>
        /// Converts the quantity to the specified unit.
        /// </summary>
        /// <param name="unit"></param>
        /// <returns></returns>
        public TSelf ConvertTo(TUnit unit)
        {
            return TSelf.Create(Value * (Unit.FactorToBase / unit.FactorToBase), unit);
        }

        /// <summary>
        /// Converts the quantity to the base unit of the quantity.
        /// </summary>
        /// <returns></returns>
        public TSelf ConvertToBaseUnit()
        {
            return ConvertTo(TUnit.BaseUnit);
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

        public override string ToString()
        {
            return ToString(CultureInfo.CurrentCulture);
        }

        public string ToString(string format)
        {
            return ToString(format, CultureInfo.CurrentCulture);
        }

        public string ToString(CultureInfo culture)
        {
            return ToString("v u", culture);
        }

        [GeneratedRegex(@"[vV](\{(?<VALUE_FORMAT>.+)\})?")]
        private static partial Regex ValueRegex { get; }
        [GeneratedRegex(@"[uU](\{(?<UNIT_FORMAT>.+)\})?")]
        private static partial Regex UnitRegex { get; }

        /// <summary>
        /// Returns a string representation of the quantity using the specified format.
        /// </summary>
        /// <param name="format"></param>
        /// <param name="formatProvider"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public string ToString(string format, IFormatProvider formatProvider)
        {
            string valueFormat = format;
            string unitFormat = format;
            var valueFormatMatch = ValueRegex.Match(format);
            if (valueFormatMatch.Success)
            {
                valueFormat = valueFormatMatch.Groups["VALUE_FORMAT"].Value;
            }

            var unitFormatMatch = UnitRegex.Match(format);
            if (unitFormatMatch.Success)
            {
                unitFormat = $"{unitFormatMatch.Groups["TYPE"].Value}{unitFormatMatch.Groups["UNIT_FORMAT"].Value}";
            }

            var str = ValueRegex.Replace(format, Value.ToString(valueFormat, formatProvider));
            return UnitRegex.Replace(str, Unit.ToString(unitFormat, formatProvider));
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
            if (string.IsNullOrWhiteSpace(s))
            {
                result = null;
                return false;
            }
            
            s = s?.Trim();

            if (!char.IsDigit(s[0]))
            {
                result = null;
                return false;
            }

            var frmt = provider as CultureInfo ?? CultureInfo.CurrentCulture;

            int i = 0;
            var span = s.AsSpan();

            while (i < span.Length && (char.IsDigit(span[i]) || span[i] == '.' || span[i] == ','))
            {
                i++;
            }

            if (!double.TryParse(span[..i], NumberStyles.Float | NumberStyles.AllowThousands, provider, out double value))
            {
                result = null;
                return false;
            }

            if (!TUnit.TryParse(span[i..].ToString(), provider, out var unit))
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
