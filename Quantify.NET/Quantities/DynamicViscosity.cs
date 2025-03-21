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
                return time.WithValue(left.Value / right.Value);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return TimeUnit.BaseUnit.WithValue(leftBase.Value / rightBase.Value);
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
                return pressure.WithValue(left.Value / right.Value);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return PressureUnit.BaseUnit.WithValue(leftBase.Value / rightBase.Value);
        }
    }
}
