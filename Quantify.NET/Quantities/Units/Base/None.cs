using Quantify.NET.Contracts;
using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.SI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quantify.NET.Quantities.Units.Base
{
    public sealed record None : Unit<None, None>, IQuantity<None, None>, IUnitMetadata<None>, IQuantityMetadata<None, None>
    {
        private None(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        public static None BaseUnit => new None("None", "None", 0, false);

        public static None[] Units { get; } = GenerateUnits();

        public static Dimensions Dimensions => throw new NotImplementedException();

        public None Unit => this;
        public double Value { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
        string IQuantity.Unit { get => Unit; set => throw new NotSupportedException(); }
        None IQuantity<None, None>.Unit { get => Unit; set => throw new NotImplementedException(); }

        public static None Create(double value, None unit)
        {
            return unit;
        }

        protected override None Create(string abbreviation, string name, double factor, bool isPrefixAllowed)
        {
            return this;
        }
    }
}
