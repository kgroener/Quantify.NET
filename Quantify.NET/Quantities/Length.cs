using Quantify.NET.Extensions;
using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Attributes;
using System;
using System.Globalization;
using Quantify.NET.Quantities.Base.Contracts;
using System.Numerics;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Represents the quantity of length, the extent of something along its greatest dimension or the extent of space between two points. The SI unit is the meter (m).
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Length : IQuantity<Length, double, LengthUnit>,
        IDivisionOperators<Length, Time, Velocity>,
        IMultiplyOperators<Length, Length, Area>
    {
        public static Area operator *(Length left, Length right)
        {
            var unit = left.Unit;
            var convertedRight = right.ConvertTo(unit);

            return Area.Create(left.Value * convertedRight.Value, AreaUnit.Create(unit));
        }

        public static Velocity operator /(Length left, Time right)
        {
            return Velocity.Create(left.Value / right.Value, VelocityUnit.Create(left.Unit, right.Unit));
        }
    }
}
