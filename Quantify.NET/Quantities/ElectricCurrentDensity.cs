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
    /// Electric current density is the electric current per unit area.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct ElectricCurrentDensity : IQuantity<ElectricCurrentDensity, double, ElectricCurrentDensityUnit>,
        IMultiplyOperators<ElectricCurrentDensity, Area, ElectricCurrent>
    {


        /// <summary>
        /// Multiplies an electric current density by an area resulting in electric current (I = J*A).
        /// </summary>
        public static ElectricCurrent operator *(ElectricCurrentDensity left, Area right)
        {
            return ElectricCurrent.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, ElectricCurrentUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies an area by an electric current density resulting in electric current (I = A*J).
        /// </summary>
        public static ElectricCurrent operator *(Area left, ElectricCurrentDensity right)
        {
            return ElectricCurrent.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, ElectricCurrentUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an electric current by an electric current density resulting in area (A = I/J).
        /// </summary>
        public static Area operator /(ElectricCurrent left, ElectricCurrentDensity right)
        {
            return Area.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, AreaUnit.BaseUnit);
        }
    }
}
