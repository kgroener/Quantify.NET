using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using System.Numerics;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Pressure is the force applied perpendicular to the surface of an object per unit area over which that force is distributed.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Pressure : IQuantity<Pressure, double, PressureUnit>,
        IDivisionOperators<Pressure, Area, Force>
    {
        /// <summary>
        /// Divides the pressure by area resulting in force
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Force operator /(Pressure left, Area right)
        {
            if (left.Unit.TryGetComponents(out ForceUnit? force, out AreaUnit? area))
            {
                right = right.ConvertTo(area);
                return Force.Of(left.Value / right.Value, force);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return Force.Of(leftBase.Value / rightBase.Value, ForceUnit.BaseUnit);
        }
    }

    // TODO
    //[GeneratedQuantity]
    //public readonly partial struct Pressure<TOffset> : IQuantity<Pressure, double, PressureUnit<TOffset>>
    //    where TOffset : IPressureOffset
    //{ 
    
    //}

}
