using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base;
using System.Numerics;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Absity is the second time-integral of displacement
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Absity : IQuantity<Absity, double, AbsityUnit>,
        IDivisionOperators<Absity, Time, Absement>,
        IDivisionOperators<Absity, Absement, Time>,
        IMultiplyOperators<Absity, Time, Abseleration>
    {
        /// <summary>
        /// Divides absity by time resulting in absement.
        /// </summary>
        public static Absement operator /(Absity left, Time right)
        {
            var (value, time, lengthUnit, timeUnit) = ArithmeticHelper.AlignKinematic(left.Value, left.Unit, right);
            return Absement.Of(value / time, AbsementUnit.CreateFrom(lengthUnit, timeUnit).Simplify());
        }

        /// <summary>
        /// Divides absity by absement resulting in time.
        /// </summary>
        public static Time operator /(Absity left, Absement right)
        {
            var (l, r, timeUnit) = ArithmeticHelper.AlignKinematic(left.Value, left.Unit, right.Value, right.Unit);
            return Time.Of(l / r, timeUnit);
        }

        /// <summary>
        /// Multiplies absity by time resulting in abseleration.
        /// </summary>
        public static Abseleration operator *(Absity left, Time right)
        {
            var (value, time, lengthUnit, timeUnit) = ArithmeticHelper.AlignKinematic(left.Value, left.Unit, right);
            return Abseleration.Of(value * time, AbselerationUnit.CreateFrom(lengthUnit, timeUnit).Simplify());
        }
    }
}
