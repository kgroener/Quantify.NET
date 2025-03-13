using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    ///     Represents the quantity of electric current, the rate of flow of electrical charge per unit time. The SI unit is
    ///     the ampere (A).
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct ElectricCurrent : IQuantity<ElectricCurrent, double, ElectricCurrentUnit>,
                                                     IMultiplyOperators<ElectricCurrent, Time, ElectricCharge>
    {
        /// <summary>
        ///     Multiplies the electric current by time resulting in an electric charge
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static ElectricCharge operator *(ElectricCurrent left, Time right)
        {
            return ElectricChargeUnit.CreateFrom(left.Unit, right.Unit).WithValue(left.Value * right.Value);
        }
    }
}
