using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base;
using System.Numerics;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Abserk is the fourth time-integral of displacement
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Abserk : IQuantity<Abserk, double, AbserkUnit>,
        IDivisionOperators<Abserk, Time, Abseleration>,
        IDivisionOperators<Abserk, Abseleration, Time>,
        IMultiplyOperators<Abserk, Time, Absnap>
    {
        /// <summary>
        /// Divides abserk by time resulting in abseleration.
        /// </summary>
        public static Abseleration operator /(Abserk left, Time right)
        {
            var (value, time, lengthUnit, timeUnit) = ArithmeticHelper.AlignKinematic(left.Value, left.Unit, right);
            return Abseleration.Of(value / time, AbselerationUnit.CreateFrom(lengthUnit, timeUnit).Simplify());
        }

        /// <summary>
        /// Divides abserk by abseleration resulting in time.
        /// </summary>
        public static Time operator /(Abserk left, Abseleration right)
        {
            var (l, r, timeUnit) = ArithmeticHelper.AlignKinematic(left.Value, left.Unit, right.Value, right.Unit);
            return Time.Of(l / r, timeUnit);
        }

        /// <summary>
        /// Multiplies abserk by time resulting in absnap.
        /// </summary>
        public static Absnap operator *(Abserk left, Time right)
        {
            var (value, time, lengthUnit, timeUnit) = ArithmeticHelper.AlignKinematic(left.Value, left.Unit, right);
            return Absnap.Of(value * time, AbsnapUnit.CreateFrom(lengthUnit, timeUnit).Simplify());
        }
    }

    /// <summary>
    /// Abserk is the fourth time-integral of displacement
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Abserk<TValue> : IQuantity<Abserk<TValue>, TValue, AbserkUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
        /// <summary>
        /// Divides abserk by time resulting in abseleration.
        /// </summary>
        public static Abseleration<TValue> operator /(Abserk<TValue> left, Time<TValue> right)
        {
            var (value, time, lengthUnit, timeUnit) = ArithmeticHelper.AlignKinematic(left.Value, left.Unit, right);
            return Abseleration<TValue>.Of(value / time, AbselerationUnit.CreateFrom(lengthUnit, timeUnit).Simplify());
        }

        /// <summary>
        /// Divides abserk by abseleration resulting in time.
        /// </summary>
        public static Time<TValue> operator /(Abserk<TValue> left, Abseleration<TValue> right)
        {
            var (l, r, timeUnit) = ArithmeticHelper.AlignKinematic(left.Value, left.Unit, right.Value, right.Unit);
            return Time<TValue>.Of(l / r, timeUnit);
        }

        /// <summary>
        /// Multiplies abserk by time resulting in absnap.
        /// </summary>
        public static Absnap<TValue> operator *(Abserk<TValue> left, Time<TValue> right)
        {
            var (value, time, lengthUnit, timeUnit) = ArithmeticHelper.AlignKinematic(left.Value, left.Unit, right);
            return Absnap<TValue>.Of(value * time, AbsnapUnit.CreateFrom(lengthUnit, timeUnit).Simplify());
        }
    }
}
