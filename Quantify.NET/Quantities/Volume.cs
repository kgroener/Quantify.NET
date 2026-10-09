using Quantify.NET.Quantities.Base;
using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Volume is the quantity that expresses the three-dimensional space occupied by a substance or enclosed by a surface.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Volume : IQuantity<Volume, double, VolumeUnit>,
        IDivisionOperators<Volume, VolumeFlow, Time>,
        IDivisionOperators<Volume, Time, VolumeFlow>,
        IDivisionOperators<Volume, Area, Length>,
        IDivisionOperators<Volume, Length, Area>
    {
        

        /// <summary>
        /// Divides a volume by a length resulting in area (A = V/L).
        /// </summary>
        public static Area operator /(Volume left, Length right)
        {
            return Area.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, AreaUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a volume by an area resulting in length (L = V/A).
        /// </summary>
        public static Length operator /(Volume left, Area right)
        {
            return Length.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, LengthUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a volume by a time resulting in volume flow (Q = V/t).
        /// </summary>
        public static VolumeFlow operator /(Volume left, Time right)
        {
            if (right.Unit.Abbreviation.IndexOf('.') < 0)
            {
                return VolumeFlow.Of(left.Value / right.Value, VolumeFlowUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return VolumeFlow.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, VolumeFlowUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a volume by a volume flow resulting in time (t = V/Q).
        /// </summary>
        public static Time operator /(Volume left, VolumeFlow right)
        {
            return Time.Of(left.ConvertToBaseUnit().Value / right.ConvertTo(VolumeFlowUnit.SIBaseUnit).Value, TimeUnit.BaseUnit);
        }
    }
}
