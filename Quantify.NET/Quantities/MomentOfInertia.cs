using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Moment of inertia is a physical quantity that describes how much torque is required for a desired angular acceleration about a rotational axis. It depends on the mass distribution of the object relative to the axis of rotation.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct MomentOfInertia : IQuantity<MomentOfInertia, double, MomentOfInertiaUnit>,
        IMultiplyOperators<MomentOfInertia, AngularAcceleration, Torque>
    {

        /// <summary>
        /// Multiplies a moment of inertia by an angular acceleration resulting in torque (tau = I*alpha).
        /// </summary>
        public static Torque operator *(MomentOfInertia left, AngularAcceleration right)
        {
            return Torque.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, TorqueUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies an angular acceleration by a moment of inertia resulting in torque (tau = alpha*I).
        /// </summary>
        public static Torque operator *(AngularAcceleration left, MomentOfInertia right)
        {
            return Torque.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, TorqueUnit.BaseUnit);
        }
    }

    /// <summary>
    /// Moment of inertia is a physical quantity that describes how much torque is required for a desired angular acceleration about a rotational axis. It depends on the mass distribution of the object relative to the axis of rotation.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct MomentOfInertia<TValue> : IQuantity<MomentOfInertia<TValue>, TValue, MomentOfInertiaUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {

        /// <summary>
        /// Multiplies a moment of inertia by an angular acceleration resulting in torque (tau = I*alpha).
        /// </summary>
        public static Torque<TValue> operator *(MomentOfInertia<TValue> left, AngularAcceleration<TValue> right)
        {
            return Torque<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, TorqueUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies an angular acceleration by a moment of inertia resulting in torque (tau = alpha*I).
        /// </summary>
        public static Torque<TValue> operator *(AngularAcceleration<TValue> left, MomentOfInertia<TValue> right)
        {
            return Torque<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, TorqueUnit.BaseUnit);
        }
    }
}