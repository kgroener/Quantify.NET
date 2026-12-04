using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base;
using System.Numerics;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Abseleration is the third time-integral of displacement
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Abseleration : IQuantity<Abseleration, double, AbselerationUnit>,
        IDivisionOperators<Abseleration, Time, Absity>,
        IDivisionOperators<Abseleration, Absity, Time>,
        IMultiplyOperators<Abseleration, Time, Abserk>
    {
        /// <summary>
        /// Divides abseleration by time resulting in absity.
        /// </summary>
        public static Absity operator /(Abseleration left, Time right)
        {
            var (value, time, lengthUnit, timeUnit) = ArithmeticHelper.AlignKinematic(left.Value, left.Unit, right);
            return Absity.Of(value / time, AbsityUnit.CreateFrom(lengthUnit, timeUnit).Simplify());
        }

        /// <summary>
        /// Divides abseleration by absity resulting in time.
        /// </summary>
        public static Time operator /(Abseleration left, Absity right)
        {
            var (l, r, timeUnit) = ArithmeticHelper.AlignKinematic(left.Value, left.Unit, right.Value, right.Unit);
            return Time.Of(l / r, timeUnit);
        }

        /// <summary>
        /// Multiplies abseleration by time resulting in abserk.
        /// </summary>
        public static Abserk operator *(Abseleration left, Time right)
        {
            var (value, time, lengthUnit, timeUnit) = ArithmeticHelper.AlignKinematic(left.Value, left.Unit, right);
            return Abserk.Of(value * time, AbserkUnit.CreateFrom(lengthUnit, timeUnit).Simplify());
        }
    }

    /// <summary>
    /// Abseleration is the third time-integral of displacement
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Abseleration<TValue> : IQuantity<Abseleration<TValue>, TValue, AbselerationUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
        /// <summary>
        /// Divides abseleration by time resulting in absity.
        /// </summary>
        public static Absity<TValue> operator /(Abseleration<TValue> left, Time<TValue> right)
        {
            var (value, time, lengthUnit, timeUnit) = ArithmeticHelper.AlignKinematic(left.Value, left.Unit, right);
            return Absity<TValue>.Of(value / time, AbsityUnit.CreateFrom(lengthUnit, timeUnit).Simplify());
        }

        /// <summary>
        /// Divides abseleration by absity resulting in time.
        /// </summary>
        public static Time<TValue> operator /(Abseleration<TValue> left, Absity<TValue> right)
        {
            var (l, r, timeUnit) = ArithmeticHelper.AlignKinematic(left.Value, left.Unit, right.Value, right.Unit);
            return Time<TValue>.Of(l / r, timeUnit);
        }

        /// <summary>
        /// Multiplies abseleration by time resulting in abserk.
        /// </summary>
        public static Abserk<TValue> operator *(Abseleration<TValue> left, Time<TValue> right)
        {
            var (value, time, lengthUnit, timeUnit) = ArithmeticHelper.AlignKinematic(left.Value, left.Unit, right);
            return Abserk<TValue>.Of(value * time, AbserkUnit.CreateFrom(lengthUnit, timeUnit).Simplify());
        }
    }
}
