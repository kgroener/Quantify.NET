using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using System.Numerics;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Absackle is the sixth time-integral of displacement
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Absackle : IQuantity<Absackle, double, AbsackleUnit>,
        IDivisionOperators<Absackle, Time, Absnap>,
        IDivisionOperators<Absackle, Absnap, Time>,
        IMultiplyOperators<Absackle, Time, Absop>
    {
        /// <summary>
        /// Divides absackle by time resulting in absnap.
        /// </summary>
        public static Absnap operator /(Absackle left, Time right)
        {
            var (value, time, lengthUnit, timeUnit) = ArithmeticHelper.AlignKinematic(left.Value, left.Unit, right);
            return Absnap.Of(value / time, AbsnapUnit.CreateFrom(lengthUnit, timeUnit).Simplify());
        }

        /// <summary>
        /// Divides absackle by absnap resulting in time.
        /// </summary>
        public static Time operator /(Absackle left, Absnap right)
        {
            var (l, r, timeUnit) = ArithmeticHelper.AlignKinematic(left.Value, left.Unit, right.Value, right.Unit);
            return Time.Of(l / r, timeUnit);
        }

        /// <summary>
        /// Multiplies absackle by time resulting in absop.
        /// </summary>
        public static Absop operator *(Absackle left, Time right)
        {
            var (value, time, lengthUnit, timeUnit) = ArithmeticHelper.AlignKinematic(left.Value, left.Unit, right);
            return Absop.Of(value * time, AbsopUnit.CreateFrom(lengthUnit, timeUnit).Simplify());
        }
    }

    ///// <summary>
    ///// Absackle is the sixth time-integral of displacement
    ///// </summary>
    //[GeneratedQuantity]
    //public readonly partial struct Absackle<TValue> : IQuantity<Absackle<TValue>, TValue, AbsackleUnit>,
    //    IDivisionOperators<Absackle<TValue>, Time<TValue>, Absnap<TValue>>,
    //    IDivisionOperators<Absackle<TValue>, Absnap<TValue>, Time<TValue>>,
    //    IMultiplyOperators<Absackle<TValue>, Time<TValue>, Absop<TValue>>
    //    where TValue : struct, IFloatingPoint<TValue>
    //{
    //    /// <summary>
    //    /// Divides absackle by time resulting in absnap.
    //    /// </summary>
    //    public static Absnap<TValue> operator /(Absackle<TValue> left, Time<TValue> right)
    //    {
    //        var (value, time, lengthUnit, timeUnit) = ArithmeticHelper.AlignKinematic(left.Value, left.Unit, right);
    //        return Absnap<TValue>.Of(value / time, AbsnapUnit.CreateFrom(lengthUnit, timeUnit).Simplify());
    //    }

    //    /// <summary>
    //    /// Divides absackle by absnap resulting in time.
    //    /// </summary>
    //    public static Time<TValue> operator /(Absackle<TValue> left, Absnap<TValue> right)
    //    {
    //        var (l, r, timeUnit) = ArithmeticHelper.AlignKinematic(left.Value, left.Unit, right.Value, right.Unit);
    //        return Time<TValue>.Of(l / r, timeUnit);
    //    }

    //    /// <summary>
    //    /// Multiplies absackle by time resulting in absop.
    //    /// </summary>
    //    public static Absop<TValue> operator *(Absackle<TValue> left, Time<TValue> right)
    //    {
    //        var (value, time, lengthUnit, timeUnit) = ArithmeticHelper.AlignKinematic(left.Value, left.Unit, right);
    //        return Absop<TValue>.Of(value * time, AbsopUnit.CreateFrom(lengthUnit, timeUnit).Simplify());
    //    }
    //}
}
