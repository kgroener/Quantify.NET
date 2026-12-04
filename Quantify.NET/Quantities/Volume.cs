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
            if (right.Unit.Abbreviation.IndexOf('·') < 0)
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

    /// <summary>
    /// Volume is the quantity that expresses the three-dimensional space occupied by a substance or enclosed by a surface.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Volume<TValue> : IQuantity<Volume<TValue>, TValue, VolumeUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
        

        /// <summary>
        /// Divides a volume by a length resulting in area (A = V/L).
        /// </summary>
        public static Area<TValue> operator /(Volume<TValue> left, Length<TValue> right)
        {
            return Area<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, AreaUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a volume by an area resulting in length (L = V/A).
        /// </summary>
        public static Length<TValue> operator /(Volume<TValue> left, Area<TValue> right)
        {
            return Length<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, LengthUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a volume by a time resulting in volume flow (Q = V/t).
        /// </summary>
        public static VolumeFlow<TValue> operator /(Volume<TValue> left, Time<TValue> right)
        {
            if (right.Unit.Abbreviation.IndexOf('·') < 0)
            {
                return VolumeFlow<TValue>.Of(left.Value / right.Value, VolumeFlowUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return VolumeFlow<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, VolumeFlowUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a volume by a volume flow resulting in time (t = V/Q).
        /// </summary>
        public static Time<TValue> operator /(Volume<TValue> left, VolumeFlow<TValue> right)
        {
            return Time<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertTo(VolumeFlowUnit.SIBaseUnit).Value, TimeUnit.BaseUnit);
        }
    }
}
