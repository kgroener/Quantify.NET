using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base;
using System.Numerics;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Absop is the seventh time-integral of displacement
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Absop : IQuantity<Absop, double, AbsopUnit>,
        IDivisionOperators<Absop, Time, Absackle>,
        IDivisionOperators<Absop, Absackle, Time>
    {
        /// <summary>
        /// Divides absop by time resulting in absackle.
        /// </summary>
        public static Absackle operator /(Absop left, Time right)
        {
            var (value, time, lengthUnit, timeUnit) = ArithmeticHelper.AlignKinematic(left.Value, left.Unit, right);
            return Absackle.Of(value / time, AbsackleUnit.CreateFrom(lengthUnit, timeUnit).Simplify());
        }

        /// <summary>
        /// Divides absop by absackle resulting in time.
        /// </summary>
        public static Time operator /(Absop left, Absackle right)
        {
            var (l, r, timeUnit) = ArithmeticHelper.AlignKinematic(left.Value, left.Unit, right.Value, right.Unit);
            return Time.Of(l / r, timeUnit);
        }
    }

    /// <summary>
    /// Absop is the seventh time-integral of displacement
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Absop<TValue> : IQuantity<Absop<TValue>, TValue, AbsopUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
        /// <summary>
        /// Divides absop by time resulting in absackle.
        /// </summary>
        public static Absackle<TValue> operator /(Absop<TValue> left, Time<TValue> right)
        {
            var (value, time, lengthUnit, timeUnit) = ArithmeticHelper.AlignKinematic(left.Value, left.Unit, right);
            return Absackle<TValue>.Of(value / time, AbsackleUnit.CreateFrom(lengthUnit, timeUnit).Simplify());
        }

        /// <summary>
        /// Divides absop by absackle resulting in time.
        /// </summary>
        public static Time<TValue> operator /(Absop<TValue> left, Absackle<TValue> right)
        {
            var (l, r, timeUnit) = ArithmeticHelper.AlignKinematic(left.Value, left.Unit, right.Value, right.Unit);
            return Time<TValue>.Of(l / r, timeUnit);
        }
    }
}
