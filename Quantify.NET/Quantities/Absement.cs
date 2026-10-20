using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base;
using System.Numerics;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Absement is the first time-integral of displacement
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Absement : IQuantity<Absement, double, AbsementUnit>,
        IDivisionOperators<Absement, Time, Length>,
        IDivisionOperators<Absement, Length, Time>,
        IMultiplyOperators<Absement, Time, Absity>
    {
        /// <summary>
        /// Divides absement by time resulting in length.
        /// </summary>
        public static Length operator /(Absement left, Time right)
        {
            var (value, time, lengthUnit, _) = ArithmeticHelper.AlignKinematic(left.Value, left.Unit, right);
            return Length.Of(value / time, lengthUnit);
        }

        /// <summary>
        /// Divides absement by length resulting in time.
        /// </summary>
        public static Time operator /(Absement left, Length right)
        {
            if (left.Unit.TryGetComponents(out LengthUnit? lengthUnit, out TimeUnit? timeUnit))
            {
                return Time.Of(left.Value / right.ConvertTo(lengthUnit).Value, timeUnit);
            }

            return Time.Of(left.Unit.ToSI(left.Value) / right.Unit.ToSI(right.Value), TimeUnit.SIBaseUnit);
        }

        /// <summary>
        /// Multiplies absement by time resulting in absity.
        /// </summary>
        public static Absity operator *(Absement left, Time right)
        {
            var (value, time, lengthUnit, timeUnit) = ArithmeticHelper.AlignKinematic(left.Value, left.Unit, right);
            return Absity.Of(value * time, AbsityUnit.CreateFrom(lengthUnit, timeUnit).Simplify());
        }
    }

    /// <summary>
    /// Absement is the first time-integral of displacement
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Absement<TValue> : IQuantity<Absement<TValue>, TValue, AbsementUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
        /// <summary>
        /// Divides absement by time resulting in length.
        /// </summary>
        public static Length<TValue> operator /(Absement<TValue> left, Time<TValue> right)
        {
            var (value, time, lengthUnit, _) = ArithmeticHelper.AlignKinematic(left.Value, left.Unit, right);
            return Length<TValue>.Of(value / time, lengthUnit);
        }

        /// <summary>
        /// Divides absement by length resulting in time.
        /// </summary>
        public static Time<TValue> operator /(Absement<TValue> left, Length<TValue> right)
        {
            if (left.Unit.TryGetComponents(out LengthUnit? lengthUnit, out TimeUnit? timeUnit))
            {
                return Time<TValue>.Of(left.Value / right.ConvertTo(lengthUnit).Value, timeUnit);
            }

            return Time<TValue>.Of(left.Unit.ToSI(left.Value) / right.Unit.ToSI(right.Value), TimeUnit.SIBaseUnit);
        }

        /// <summary>
        /// Multiplies absement by time resulting in absity.
        /// </summary>
        public static Absity<TValue> operator *(Absement<TValue> left, Time<TValue> right)
        {
            var (value, time, lengthUnit, timeUnit) = ArithmeticHelper.AlignKinematic(left.Value, left.Unit, right);
            return Absity<TValue>.Of(value * time, AbsityUnit.CreateFrom(lengthUnit, timeUnit).Simplify());
        }
    }
}
