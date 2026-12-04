using Quantify.NET.Quantities.Base;
using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Represents the quantity of length, the extent of something along its greatest dimension or the extent of space between two points. The SI unit is the meter (m).
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Length : IQuantity<Length, double, LengthUnit>,
        IDivisionOperators<Length, Velocity, Time>,
        IDivisionOperators<Length, Time, Velocity>,
        IMultiplyOperators<Length, Length, Area>
    {
        /// <summary>
        /// Multiplies two lengths to get an area.
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Area operator *(Length left, Length right)
        {
            var unit = left.Unit;
            var rightValue = ReferenceEquals(unit, right.Unit)
                ? right.Value
                : right.ConvertTo(unit).Value;
            var areaUnit = ReferenceEquals(unit, LengthUnit.SIBaseUnit)
                ? AreaUnit.SIBaseUnit
                : AreaUnit.CreateFrom(unit).Simplify();

            return Area.Of(left.Value * rightValue, areaUnit);
        }

        /// <summary>
        /// Divides a length by a time to get a velocity.
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Velocity operator /(Length left, Time right)
        {
            if (right.Unit.Abbreviation.IndexOf('·') < 0)
            {
                return Velocity.Of(left.Value / right.Value, VelocityUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return Velocity.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, VelocityUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a length by a velocity resulting in time (t = s/v).
        /// </summary>
        public static Time operator /(Length left, Velocity right)
        {
            return Time.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, TimeUnit.BaseUnit);
        }
    }

    /// <summary>
    /// Represents the quantity of length, the extent of something along its greatest dimension or the extent of space between two points. The SI unit is the meter (m).
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Length<TValue> : IQuantity<Length<TValue>, TValue, LengthUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
        /// <summary>
        /// Multiplies two lengths to get an area.
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Area<TValue> operator *(Length<TValue> left, Length<TValue> right)
        {
            var unit = left.Unit;
            var rightValue = ReferenceEquals(unit, right.Unit)
                ? right.Value
                : right.ConvertTo(unit).Value;
            var areaUnit = ReferenceEquals(unit, LengthUnit.Meter)
                ? AreaUnit.SIBaseUnit
                : AreaUnit.CreateFrom(unit).Simplify();

            return Area<TValue>.Of(left.Value * rightValue, areaUnit);
        }

        /// <summary>
        /// Divides a length by a time to get a velocity.
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Velocity<TValue> operator /(Length<TValue> left, Time<TValue> right)
        {
            if (right.Unit.Abbreviation.IndexOf('·') < 0)
            {
                return Velocity<TValue>.Of(left.Value / right.Value, VelocityUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return Velocity<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, VelocityUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a length by a velocity resulting in time (t = s/v).
        /// </summary>
        public static Time<TValue> operator /(Length<TValue> left, Velocity<TValue> right)
        {
            return Time<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, TimeUnit.BaseUnit);
        }
    }
}
