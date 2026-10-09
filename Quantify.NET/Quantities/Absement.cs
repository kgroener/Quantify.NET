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
}
