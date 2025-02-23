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
    public sealed class Velocity : Quantity<Velocity, VelocityUnit>, IQuantityMetadata<Velocity, VelocityUnit>
    {
        public Velocity(double value, VelocityUnit unit) : base(value, unit)
        {
        }

        public static Dimensions Dimensions { get; } = new Dimensions(length: 1, time: -1);

        public static Velocity Create(double value, VelocityUnit unit)
        {
            return new Velocity(value, unit);
        }
    }
}
