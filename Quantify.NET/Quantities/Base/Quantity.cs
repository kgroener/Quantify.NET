//using System;
//using System.Diagnostics.CodeAnalysis;
//using System.Globalization;
//using System.Numerics;
//using System.Text.RegularExpressions;
//using Quantify.NET.Extensions;
//using Quantify.NET.Quantities.Base.Contracts;
//using Quantify.NET.Quantities.Units.Base;
//using Quantify.NET.Quantities.Units.Base.Contracts;

//namespace Quantify.NET.Quantities.Base
//{

//    public abstract partial class Quantity<TSelf, TUnit> : Quantity<TSelf, double, TUnit>
//        where TSelf : Quantity<TSelf, TUnit>, IQuantityMetadata<TSelf, TUnit>
//        where TUnit : Unit<TUnit, double>, IUnitMetadata<TUnit>
//    {
//        protected Quantity(double value, TUnit unit) : base(value, unit)
//        {
//        }
//    }

//    public abstract partial class Quantity<TSelf, TValue, TUnit> : IQuantity<TSelf, TValue, TUnit>, IParsable<TSelf>, IComparable<TSelf>
//        where TSelf : Quantity<TSelf, TValue, TUnit>, IQuantityMetadata<TSelf, TValue, TUnit>
//        where TUnit : Unit<TUnit, TValue>, IUnitMetadata<TUnit>
//        where TValue : IFloatingPoint<TValue>, IComparable<TValue>
//    {


//        protected Quantity(TValue value, TUnit unit)
//        {
//            Value = value;
//            Unit = unit;
//        }

//        /// <inheritdoc />
//        public TValue Value { get; }

//        /// <inheritdoc />
//        public TUnit Unit { get; }

//        /// <inheritdoc />
//        string IQuantity.Unit => Unit.Abbreviation;

//        /// <inheritdoc />
//        public bool IsSameAs(TSelf other)
//        {
//            if (TValue.IsNaN(Value) || TValue.IsNaN(other.Value))
//            {
//                return false;
//            }

//            bool isValueInfinity = TValue.IsInfinity(Value);
//            if (isValueInfinity && TValue.IsInfinity(other.Value))
//            {
//                // Infinities are never equal
//                return false;
//            }

//            if (isValueInfinity)
//            {
//                // If the current value is infinity, we can't compare it directly.
//                // But convering it might lead to a non-infinity value. (e.g. logaritmic scaled units)
//                // So we need to compare in the other unit instead
//                var convertedSelf = ConvertTo(other.Unit);

//                return convertedSelf.Value.IsEqualWithinTolerance(other.Value);
//            }

//            var converted = other.ConvertTo(Unit);
//            return Value.IsEqualWithinTolerance(converted.Value);
//        }

//        /// <summary>
//        ///     Converts the quantity to the specified unit.
//        /// </summary>
//        /// <param name="unit"></param>
//        /// <returns></returns>
//        public TSelf ConvertTo(TUnit unit)
//        {
//            return TSelf.Create(Unit.Convert(Value, unit), unit);
//        }

//        /// <summary>
//        /// Converts the quantity to the base unit of the quantity.
//        /// </summary>
//        /// <returns></returns>
//        public TSelf ConvertToBaseUnit()
//        {
//            return ConvertTo(TUnit.SIBaseUnit);
//        }

//        /// <inheritdoc />
//        public override bool Equals(object obj)
//        {
//            return Equals(obj as TSelf);
//        }

//        protected bool Equals(Quantity<TSelf, TValue, TUnit> other)
//        {
//            return Equals(other as TSelf);
//        }

//        /// <inheritdoc />
//        public override int GetHashCode()
//        {
//            return HashCode.Combine(Value, Unit);
//        }

//        /// <summary>
//        /// </summary>
//        /// <param name="other"></param>
//        /// <returns></returns>
//        public bool Equals(TSelf? other)
//        {
//            if (other is null)
//            {
//                return false;
//            }

//            return Value.IsEqualWithinTolerance(other.Value) && Unit.Equals(other.Unit);
//        }

//        /// <inheritdoc />
//        public int CompareTo(TSelf other)
//        {
//            var converted = other.ConvertTo(Unit);

//            bool isAlmostEqual = Value.IsEqualWithinTolerance(converted.Value);
//            return isAlmostEqual ? 0 : Value.CompareTo(converted.Value);
//        }

//        public override string ToString()
//        {
//            return ToString(CultureInfo.CurrentCulture);
//        }

//        public string ToString(string format)
//        {
//            return ToString(format, CultureInfo.CurrentCulture);
//        }

//        public string ToString(CultureInfo culture)
//        {
//            return ToString("v u", culture);
//        }

        

//        /// <summary>
//        /// Returns a string representation of the quantity using the specified format.
//        /// </summary>
//        /// <param name="format"></param>
//        /// <param name="formatProvider"></param>
//        /// <returns></returns>
//        /// <exception cref="ArgumentException"></exception>
//        public string ToString(string format, IFormatProvider formatProvider)
//        {
//            string valueFormat = format;
//            string unitFormat = format;
//            var valueFormatMatch = Regexes.ValueRegex.Match(format);
//            if (valueFormatMatch.Success)
//            {
//                valueFormat = valueFormatMatch.Groups["VALUE_FORMAT"].Value;
//            }

//            var unitFormatMatch = Regexes.UnitRegex.Match(format);
//            if (unitFormatMatch.Success)
//            {
//                unitFormat = $"{unitFormatMatch.Groups["TYPE"].Value}{unitFormatMatch.Groups["UNIT_FORMAT"].Value}";
//            }

//            var str = Regexes.ValueRegex.Replace(format, Value.ToString(valueFormat, formatProvider));
//            return Regexes.UnitRegex.Replace(str, Unit.ToString(unitFormat, formatProvider));
//        }

//        private static TSelf ParseInternal(string s, IFormatProvider provider)
//        {
//            if (!TryParseInternal(s, provider, out TSelf result))
//            {
//                throw new ArgumentException($"'{s}' is not recognized as a valid quantity of {typeof(TSelf)}");
//            }

//            return result;
//        }

//        private static bool TryParseInternal(string s, IFormatProvider provider, [MaybeNullWhen(false)] out TSelf result)
//        {
//            if (string.IsNullOrWhiteSpace(s))
//            {
//                result = null;
//                return false;
//            }

//            s = s?.Trim();

//            if (!char.IsDigit(s[0]))
//            {
//                result = null;
//                return false;
//            }

//            var frmt = provider as CultureInfo ?? CultureInfo.CurrentCulture;

//            int i = 0;
//            var span = s.AsSpan();

//            while (i < span.Length && (char.IsDigit(span[i]) || span[i] == '.' || span[i] == ','))
//            {
//                i++;
//            }

//            if (!TValue.TryParse(span[..i], NumberStyles.Float | NumberStyles.AllowThousands, provider, out TValue? value))
//            {
//                result = null;
//                return false;
//            }

//            if (!TUnit.TryParse(span[i..].ToString(), provider, out var unit))
//            {
//                result = null;
//                return false;
//            }

//            result = TSelf.Create(value, unit);
//            return true;
//        }

//        public static TSelf Parse(string s)
//        {
//            return Parse(s, null);
//        }

//        public static TSelf Parse(string s, IFormatProvider provider)
//        {
//            return ParseInternal(s, provider);
//        }

//        public static bool TryParse([NotNullWhen(true)] string s, [MaybeNullWhen(false)] out TSelf result)
//        {
//            return TryParse(s, null, out result);
//        }

//        public static bool TryParse([NotNullWhen(true)] string s, IFormatProvider provider, [MaybeNullWhen(false)] out TSelf result)
//        {
//            return TryParseInternal(s, provider, out result);
//        }

//        public static implicit operator TValue(Quantity<TSelf, TValue, TUnit> quantity)
//        {
//            return quantity.Value;
//        }

//        public static explicit operator string(Quantity<TSelf, TValue, TUnit> quantity)
//        {
//            return quantity.ToString();
//        }

//        public static bool operator ==(Quantity<TSelf, TValue, TUnit> left, Quantity<TSelf, TValue, TUnit> right)
//        {
//            return left.IsSameAs((TSelf)right);
//        }

//        public static bool operator !=(Quantity<TSelf, TValue, TUnit> left, Quantity<TSelf, TValue, TUnit> right)
//        {
//            return !left.IsSameAs((TSelf)right);
//        }

//        public static bool operator <(Quantity<TSelf, TValue, TUnit> left, Quantity<TSelf, TValue, TUnit> right)
//        {
//            return left.CompareTo((TSelf)right) < 0;
//        }

//        public static bool operator >(Quantity<TSelf, TValue, TUnit> left, Quantity<TSelf, TValue, TUnit> right)
//        {
//            return left.CompareTo((TSelf)right) > 0;
//        }

//        public static bool operator <=(Quantity<TSelf, TValue, TUnit> left, Quantity<TSelf, TValue, TUnit> right)
//        {
//            return left.CompareTo((TSelf)right) <= 0;
//        }

//        public static bool operator >=(Quantity<TSelf, TValue, TUnit> left, Quantity<TSelf, TValue, TUnit> right)
//        {
//            return left.CompareTo((TSelf)right) >= 0;
//        }
//    }
//}
