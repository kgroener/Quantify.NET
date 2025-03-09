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
        /// <summary>
        /// Devides the <see cref="AbsorbedDose"/> by the <see cref="Time"/> to get the <see cref="AbsorbedDoseRate"/>.
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static AbsorbedDoseRate operator /(AbsorbedDose left, Time right)
        {
            return AbsorbedDoseRate.Create(left.Value / right.Value, AbsorbedDoseRateUnit.CreateFrom(left.Unit, right.Unit));
        }
    }
}
