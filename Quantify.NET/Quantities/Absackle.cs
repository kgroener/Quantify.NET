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
    public sealed class Absackle : Quantity<Absackle, AbsackleUnit>, IQuantityMetadata<Absackle, AbsackleUnit>
    {
        public Absackle(double value, AbsackleUnit unit) : base(value, unit)
        {
        }

        public static Dimensions Dimensions { get; } =new(length: 1, time: 6);

        public static Absackle Create(double value, AbsackleUnit unit)
        {
            return new Absackle(value, unit);
        }
    }
}
