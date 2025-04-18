using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// The electric charge density is a measure of the electric charge per unit volume.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct ElectricChargeDensity : IQuantity<ElectricChargeDensity, double, ElectricChargeDensityUnit>,
        IMultiplyOperators<ElectricChargeDensity, Volume, ElectricCharge>
    {
        /// <summary>
        /// Multiplies the electric charge density by volume resulting in electric charge
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static ElectricCharge operator *(ElectricChargeDensity left, Volume right)
        {
            if (left.Unit.TryGetComponents(out ElectricChargeUnit? electricCharge, out VolumeUnit? volume))
            {
                right = right.ConvertTo(volume);
                return ElectricCharge.Of(left.Value * right.Value, electricCharge);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return ElectricCharge.Of(leftBase.Value * rightBase.Value, ElectricChargeUnit.BaseUnit);
        }
    }
}
