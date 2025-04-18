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
    /// Dynamic viscosity is a measure of a fluid's resistance to deformation.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct DynamicViscosity : IQuantity<DynamicViscosity, double, DynamicViscosityUnit>,
        IDivisionOperators<DynamicViscosity, Pressure, Time>,
        IDivisionOperators<DynamicViscosity, Time, Pressure>
    {
        /// <summary>
        /// Divides the dynamic viscosity by pressure resulting in time
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Time operator /(DynamicViscosity left, Pressure right)
        {
            if (left.Unit.TryGetComponents(out PressureUnit? pressure, out TimeUnit? time))
            {
                right = right.ConvertTo(pressure);
                return Time.Of(left.Value / right.Value, time);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return Time.Of(leftBase.Value / rightBase.Value, TimeUnit.BaseUnit);
        }

        /// <summary>
        /// Divides the dynamic viscosity by time resulting in pressure
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Pressure operator /(DynamicViscosity left, Time right)
        {
            if (left.Unit.TryGetComponents(out PressureUnit? pressure, out TimeUnit? time))
            {
                right = right.ConvertTo(time);
                return Pressure.Of(left.Value / right.Value, pressure);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return Pressure.Of(leftBase.Value / rightBase.Value, PressureUnit.BaseUnit);
        }
    }
}
