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
    public sealed class AbsorbedDoseRate : Quantity<AbsorbedDoseRate, AbsorbedDoseRateUnit>, IQuantityMetadata<AbsorbedDoseRate, AbsorbedDoseRateUnit>
    {
        public AbsorbedDoseRate(double value, AbsorbedDoseRateUnit unit) : base(value, unit)
        {
        }

        public static Dimensions Dimensions => throw new NotImplementedException();

        public static AbsorbedDoseRate Create(double value, AbsorbedDoseRateUnit unit)
        {
            return new AbsorbedDoseRate(value, unit);
        }
    }
}
