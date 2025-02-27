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
    public sealed class Area : Quantity<Area, AreaUnit>, IQuantityMetadata<Area, AreaUnit>
    {
        public Area(double value, AreaUnit unit) : base(value, unit)
        {
        }

        public static Dimensions Dimensions { get; } = new Dimensions(length: 2);

        public static Area Create(double value, AreaUnit unit)
        {
            return new Area(value, unit);
        }
    }
}
