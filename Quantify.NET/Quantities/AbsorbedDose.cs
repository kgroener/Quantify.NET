using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Attributes;
using System.Numerics;

namespace Quantify.NET.Quantities
{
    /// <summary>
    ///    The absorbed dose is the amount of energy absorbed per unit mass.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct AbsorbedDose : IQuantity<AbsorbedDose, double, AbsorbedDoseUnit>,
        IDivisionOperators<AbsorbedDose, Time, AbsorbedDoseRate>
    {
        public static AbsorbedDoseRate operator /(AbsorbedDose left, Time right)
        {
            return AbsorbedDoseRate.Create(left.Value / right.Value, AbsorbedDoseRateUnit.CreateFrom(left.Unit, right.Unit));
        }
    }
}
