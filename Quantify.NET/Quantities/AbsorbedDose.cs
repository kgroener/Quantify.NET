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
    public sealed class AbsorbedDose : Quantity<AbsorbedDose, AbsorbedDoseUnit>, IQuantityMetadata<AbsorbedDose, AbsorbedDoseUnit>
    {
        public AbsorbedDose(double value, AbsorbedDoseUnit unit) : base(value, unit)
        {
        }

        public static Dimensions Dimensions { get; } = new(length: 2, time: -2);

        public static AbsorbedDose Create(double value, AbsorbedDoseUnit unit)
        {
            return new AbsorbedDose(value, unit);
        }
    }
}
