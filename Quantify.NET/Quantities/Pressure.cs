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
        IDivisionOperators<Pressure, Force, Area>,
        IDivisionOperators<Pressure, Area, Force>
    {
        /// <summary>
        /// Divides the pressure by force resulting in area
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Area operator /(Pressure left, Force right)
        {
            if (left.Unit.TryGetComponents(out ForceUnit? force, out AreaUnit? area))
            {
                right = right.ConvertTo(force);
                return area.WithValue(left.Value / right.Value);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return AreaUnit.BaseUnit.WithValue(leftBase.Value / rightBase.Value);
        }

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
                return force.WithValue(left.Value / right.Value);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return ForceUnit.BaseUnit.WithValue(leftBase.Value / rightBase.Value);
        }
    }

    // TODO
    //[GeneratedQuantity]
    //public readonly partial struct Pressure<TOffset> : IQuantity<Pressure, double, PressureUnit<TOffset>>
    //    where TOffset : IPressureOffset
    //{ 
    
    //}

}
