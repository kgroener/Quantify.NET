using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// In physics and many other areas of science and engineering the intensity or flux of radiant energy is the power transferred per unit area, where the area is measured on the plane perpendicular to the direction of propagation of the energy.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Intensity : IQuantity<Intensity, double, IntensityUnit>,
        IMultiplyOperators<Intensity, Area, Power>
    {

        /// <summary>
        /// Multiplies an intensity by an area resulting in power (P = I*A).
        /// </summary>
        public static Power operator *(Intensity left, Area right)
        {
            return Power.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, PowerUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies an area by an intensity resulting in power (P = A*I).
        /// </summary>
        public static Power operator *(Area left, Intensity right)
        {
            return Power.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, PowerUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a power by an intensity resulting in area (A = P/I).
        /// </summary>
        public static Area operator /(Power left, Intensity right)
        {
            return Area.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, AreaUnit.BaseUnit);
        }
    }
}
