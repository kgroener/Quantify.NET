using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.SI;
using Quantify.NET.Quantities.Units;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quantify.NET.Quantities
{
    public sealed class Power : Quantity<Power, PowerUnit>, IQuantityMetadata<Power, PowerUnit>
    {
        public Power(double value, PowerUnit unit) : base(value, unit)
        {
        }

        public static Dimensions Dimensions { get; } = new Dimensions(mass: 1, length: 2, time: -3);

        public static Power Create(double value, PowerUnit unit)
        {
            return new Power(value, unit);
        }
    }
}
