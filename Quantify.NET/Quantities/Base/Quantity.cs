using System;
using System.Text.RegularExpressions;
using Quantify.NET.Contracts;
using Quantify.NET.Quantities.Units.Base;

namespace Quantify.NET.Quantities.Base
{
    public abstract class Quantity<TSelf, TUnit> : IQuantity<TSelf, TUnit>
        where TSelf : Quantity<TSelf, TUnit>, IContainUnits<TSelf, TUnit>, IQuantityDimensions, IParsable<TSelf>
        where TUnit : Unit<TSelf, TUnit>, IQuantityUnit<TUnit>, IParsable<TUnit>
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
            get => Unit;
            set => Unit = (TUnit)value;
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
    }
}
