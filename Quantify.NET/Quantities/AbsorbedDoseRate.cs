using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using System.Numerics;

namespace Quantify.NET.Quantities
{
    /// <summary>
    ///    The absorbed dose rate is the amount of energy absorbed per unit mass per unit time.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct AbsorbedDoseRate : IQuantity<AbsorbedDoseRate, double, AbsorbedDoseRateUnit>, 
        IMultiplyOperators<AbsorbedDoseRate, Time, AbsorbedDose>
    {
        /// <summary>
        /// Multiplies an absorbed dose rate by a time to get the absorbed dose.
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static AbsorbedDose operator *(AbsorbedDoseRate left, Time right)
        {
            if (left.Unit.TryGetComponents(out AbsorbedDoseUnit? dose, out TimeUnit? leftTime))
            {
                right = right.ConvertTo(leftTime);

                return AbsorbedDose.Of(left.Value * right.Value, dose);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return AbsorbedDose.Of(leftBase.Value * rightBase.Value, AbsorbedDoseUnit.SIBaseUnit);
        }

        /// <summary>
        /// Multiplies a time by an absorbed dose rate to get the absorbed dose.
        /// </summary>
        public static AbsorbedDose operator *(Time left, AbsorbedDoseRate right) => right * left;
    }

    /// <summary>
    ///    The absorbed dose rate is the amount of energy absorbed per unit mass per unit time.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct AbsorbedDoseRate<TValue> : IQuantity<AbsorbedDoseRate<TValue>, TValue, AbsorbedDoseRateUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
        /// <summary>
        /// Multiplies an absorbed dose rate by a time to get the absorbed dose.
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static AbsorbedDose<TValue> operator *(AbsorbedDoseRate<TValue> left, Time<TValue> right)
        {
            if (left.Unit.TryGetComponents(out AbsorbedDoseUnit? dose, out TimeUnit? leftTime))
            {
                right = right.ConvertTo(leftTime);

                return AbsorbedDose<TValue>.Of(left.Value * right.Value, dose);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return AbsorbedDose<TValue>.Of(leftBase.Value * rightBase.Value, AbsorbedDoseUnit.SIBaseUnit);
        }

        /// <summary>
        /// Multiplies a time by an absorbed dose rate to get the absorbed dose.
        /// </summary>
        public static AbsorbedDose<TValue> operator *(Time<TValue> left, AbsorbedDoseRate<TValue> right) => right * left;
    }
}
