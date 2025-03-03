using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using System.Numerics;

namespace Quantify.NET.Quantities
{
    [GeneratedQuantity]
    public readonly partial struct AbsorbedDoseRate : IQuantity<AbsorbedDoseRate, double, AbsorbedDoseRateUnit>, 
        IMultiplyOperators<AbsorbedDoseRate, Time, AbsorbedDose>
    {
        public static AbsorbedDose operator *(AbsorbedDoseRate left, Time right)
        {
            var siLeft = left.ConvertToBaseUnit();
            var siRight = right.ConvertToBaseUnit();

            var newValue = siLeft.Value * siRight.Value;

            return AbsorbedDose.Create(newValue, AbsorbedDoseUnit.SIBaseUnit);
        }
    }
}
