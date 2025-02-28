using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.SI;
using Quantify.NET.Quantities.Units;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Quantify.NET.Quantities
{
    public sealed class AbsorbedDoseRate : Quantity<AbsorbedDoseRate, AbsorbedDoseRateUnit>, 
        IQuantityMetadata<AbsorbedDoseRate, AbsorbedDoseRateUnit>,
        IMultiplyOperators<AbsorbedDoseRate, Time, AbsorbedDose>
    {
        public AbsorbedDoseRate(double value, AbsorbedDoseRateUnit unit) : base(value, unit)
        {
        }

        public static Dimensions Dimensions { get; } = new(length: 2, time: -3);

        public static AbsorbedDoseRate Create(double value, AbsorbedDoseRateUnit unit)
        {
            return new AbsorbedDoseRate(value, unit);
        }

        public static AbsorbedDose operator *(AbsorbedDoseRate left, Time right)
        {
            var siLeft = left.ConvertToBaseUnit();
            var siRight = right.ConvertToBaseUnit();

            var newValue = siLeft.Value * siRight.Value;

            return AbsorbedDose.Create(newValue, AbsorbedDoseUnit.SIBaseUnit);
        }
    }
}
