using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using System.Numerics;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Represents the quantity of acceleration, a measure of the rate of change of velocity of an object with respect to time. The SI unit is the meter per second squared (m/s²).
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Acceleration : IQuantity<Acceleration, double, AccelerationUnit>,
        IDivisionOperators<Acceleration, Time, Jerk>,
        IMultiplyOperators<Acceleration, Time, Velocity>,
        IMultiplyOperators<Acceleration, Mass, Force>
    {
        /// <summary>
        /// Multiplies an acceleration by a time to get the velocity (v = a·t).
        /// </summary>
        public static Velocity operator *(Acceleration left, Time right)
        {
            var (value, time, lengthUnit, timeUnit) = ArithmeticHelper.AlignKinematic(left.Value, left.Unit, right);
            return Velocity.Of(value * time, VelocityUnit.CreateFrom(lengthUnit, timeUnit).Simplify());
        }

        /// <summary>
        /// Multiplies a time by an acceleration to get the velocity (v = a·t).
        /// </summary>
        public static Velocity operator *(Time left, Acceleration right) => right * left;

        /// <summary>
        /// Multiplies an acceleration by a mass to get the force (F = m·a).
        /// </summary>
        public static Force operator *(Acceleration left, Mass right)
        {
            return Force.Of(left.Value * right.Value, ForceUnit.CreateFrom(right.Unit, left.Unit).Simplify());
        }

        /// <summary>
        /// Multiplies a mass by an acceleration to get the force (F = m·a).
        /// </summary>
        public static Force operator *(Mass left, Acceleration right) => right * left;

        /// <summary>
        /// Divides an acceleration by a time resulting in jerk (j = a/t).
        /// </summary>
        public static Jerk operator /(Acceleration left, Time right)
        {
            return Jerk.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, JerkUnit.BaseUnit);
        }
    }

    /// <summary>
    /// Represents the quantity of acceleration, a measure of the rate of change of velocity of an object with respect to time. The SI unit is the meter per second squared (m/s²).
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Acceleration<TValue> : IQuantity<Acceleration<TValue>, TValue, AccelerationUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
        /// <summary>
        /// Multiplies an acceleration by a time to get the velocity (v = a·t).
        /// </summary>
        public static Velocity<TValue> operator *(Acceleration<TValue> left, Time<TValue> right)
        {
            var (value, time, lengthUnit, timeUnit) = ArithmeticHelper.AlignKinematic(left.Value, left.Unit, right);
            return Velocity<TValue>.Of(value * time, VelocityUnit.CreateFrom(lengthUnit, timeUnit).Simplify());
        }

        /// <summary>
        /// Multiplies a time by an acceleration to get the velocity (v = a·t).
        /// </summary>
        public static Velocity<TValue> operator *(Time<TValue> left, Acceleration<TValue> right) => right * left;

        /// <summary>
        /// Multiplies an acceleration by a mass to get the force (F = m·a).
        /// </summary>
        public static Force<TValue> operator *(Acceleration<TValue> left, Mass<TValue> right)
        {
            return Force<TValue>.Of(left.Value * right.Value, ForceUnit.CreateFrom(right.Unit, left.Unit).Simplify());
        }

        /// <summary>
        /// Multiplies a mass by an acceleration to get the force (F = m·a).
        /// </summary>
        public static Force<TValue> operator *(Mass<TValue> left, Acceleration<TValue> right) => right * left;

        /// <summary>
        /// Divides an acceleration by a time resulting in jerk (j = a/t).
        /// </summary>
        public static Jerk<TValue> operator /(Acceleration<TValue> left, Time<TValue> right)
        {
            return Jerk<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, JerkUnit.BaseUnit);
        }
    }
}
