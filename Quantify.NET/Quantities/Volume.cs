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
    public sealed class Volume : Quantity<Volume, VolumeUnit>, IQuantityMetadata<Volume, VolumeUnit>
    {
        public Volume(double value, VolumeUnit unit) : base(value, unit)
        {
        }

        public static Dimensions Dimensions { get;  } = new Dimensions(length: 3);

        public static Volume Create(double value, VolumeUnit unit)
        {
            return new Volume(value, unit);
        }
    }
}
