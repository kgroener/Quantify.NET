using System;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.SI;
using Quantify.NET.Quantities.Units.Base.Contracts;

namespace Quantify.NET.Quantities.Units.Base
{
    public sealed record None : Unit<None, None>, IQuantity<None, None>, IUnitMetadata<None>, IQuantityMetadata<None, None>
    {
        private None(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        public static None Unit { get; } = new("None", "None", 0, false);

        public static None SIBaseUnit => Unit;

        public static Dimensions Dimensions => default;

        /// <inheritdoc />
        public None ConvertTo(None unit)
        {
            return this;
        }

        /// <inheritdoc />
        public bool IsSameAs(None other)
        {
            return true;
        }

        public double Value => throw new NotSupportedException();
        string IQuantity.Unit => Unit;
        None IQuantity<None, None>.Unit => Unit;

        public static None Create(double value, None unit)
        {
            return unit;
        }

        protected override None Create(string abbreviation, string name, double factor, bool isPrefixAllowed)
        {
            return this;
        }

        /// <inheritdoc />
        protected override None Create(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI)
        {
            return this;
        }
    }
}
