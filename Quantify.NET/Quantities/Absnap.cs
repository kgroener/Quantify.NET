using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base;
using System.Numerics;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Absnap is the fifth time-integral of displacement
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Absnap : IQuantity<Absnap, double, AbsnapUnit>,
        IDivisionOperators<Absnap, Time, Abserk>,
        IDivisionOperators<Absnap, Abserk, Time>,
        IMultiplyOperators<Absnap, Time, Absackle>
    {
        /// <summary>
        /// Divides absnap by time resulting in abserk.
        /// </summary>
        public static Abserk operator /(Absnap left, Time right)
        {
            var (value, time, lengthUnit, timeUnit) = ArithmeticHelper.AlignKinematic(left.Value, left.Unit, right);
            return Abserk.Of(value / time, AbserkUnit.CreateFrom(lengthUnit, timeUnit).Simplify());
        }

        /// <summary>
        /// Divides absnap by abserk resulting in time.
        /// </summary>
        public static Time operator /(Absnap left, Abserk right)
        {
            var (l, r, timeUnit) = ArithmeticHelper.AlignKinematic(left.Value, left.Unit, right.Value, right.Unit);
            return Time.Of(l / r, timeUnit);
        }

        /// <summary>
        /// Multiplies absnap by time resulting in absackle.
        /// </summary>
        public static Absackle operator *(Absnap left, Time right)
        {
            var (value, time, lengthUnit, timeUnit) = ArithmeticHelper.AlignKinematic(left.Value, left.Unit, right);
            return Absackle.Of(value * time, AbsackleUnit.CreateFrom(lengthUnit, timeUnit).Simplify());
        }
    }

    /// <summary>
    /// Absnap is the fifth time-integral of displacement
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Absnap<TValue> : IQuantity<Absnap<TValue>, TValue, AbsnapUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
        /// <summary>
        /// Divides absnap by time resulting in abserk.
        /// </summary>
        public static Abserk<TValue> operator /(Absnap<TValue> left, Time<TValue> right)
        {
            var (value, time, lengthUnit, timeUnit) = ArithmeticHelper.AlignKinematic(left.Value, left.Unit, right);
            return Abserk<TValue>.Of(value / time, AbserkUnit.CreateFrom(lengthUnit, timeUnit).Simplify());
        }

        /// <summary>
        /// Divides absnap by abserk resulting in time.
        /// </summary>
        public static Time<TValue> operator /(Absnap<TValue> left, Abserk<TValue> right)
        {
            var (l, r, timeUnit) = ArithmeticHelper.AlignKinematic(left.Value, left.Unit, right.Value, right.Unit);
            return Time<TValue>.Of(l / r, timeUnit);
        }

        /// <summary>
        /// Multiplies absnap by time resulting in absackle.
        /// </summary>
        public static Absackle<TValue> operator *(Absnap<TValue> left, Time<TValue> right)
        {
            var (value, time, lengthUnit, timeUnit) = ArithmeticHelper.AlignKinematic(left.Value, left.Unit, right);
            return Absackle<TValue>.Of(value * time, AbsackleUnit.CreateFrom(lengthUnit, timeUnit).Simplify());
        }
    }
}
