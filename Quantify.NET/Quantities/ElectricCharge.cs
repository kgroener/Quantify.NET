using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    ///     Electric charge is a physical property of matter that causes it to experience a force when placed in an
    ///     electromagnetic field.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct ElectricCharge : IQuantity<ElectricCharge, double, ElectricChargeUnit>,
                                                    IDivisionOperators<ElectricCharge, Time, ElectricCurrent>,
                                                    IDivisionOperators<ElectricCharge, ElectricCurrent, Time>
    {
        /// <summary>
        ///     Divides the electric charge by time resulting in an electric current
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static ElectricCurrent operator /(ElectricCharge left, Time right)
        {
            if (left.Unit.TryGetComponents(out var electricCurrent, out var time))
            {
                right = right.ConvertTo(time);

                return ElectricCurrent.Of(left.Value / right.Value, electricCurrent);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return ElectricCurrent.Of(leftBase.Value / rightBase.Value, ElectricCurrentUnit.BaseUnit);
        }

        /// <summary>
        ///     Divides the electric charge by an electric current resulting in a time
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Time operator /(ElectricCharge left, ElectricCurrent right)
        {
            if (left.Unit.TryGetComponents(out var electricCurrent, out var time))
            {
                right = right.ConvertTo(electricCurrent);

                return Time.Of(left.Value / right.Value, time);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return Time.Of(leftBase.Value / rightBase.Value, TimeUnit.BaseUnit);
        }
    }
}
