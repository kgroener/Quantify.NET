using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;
using System;
using System.Numerics;

namespace Quantify.NET.Extensions
{
    /// <summary>
    /// Extensions for quantities.
    /// </summary>
    public static class QuantityExtensions
    {
        /// <summary>
        /// Converts a double-precision volume flow from one set of conditions to another using the ideal gas law.
        /// </summary>
        /// <typeparam name="TConditionsFrom">The source conditions.</typeparam>
        /// <typeparam name="TConditionsTo">The target conditions.</typeparam>
        /// <param name="flow">The flow to convert.</param>
        /// <param name="conditions">A non-null type token for <typeparamref name="TConditionsTo"/>. Conditions are static properties of the condition type.</param>
        /// <returns>The flow expressed at the target conditions.</returns>
        public static VolumeFlow<double, TConditionsTo> ConvertUsingIdealGasLaw<TConditionsFrom, TConditionsTo>(this VolumeFlow<double, TConditionsFrom> flow, TConditionsTo conditions)
            where TConditionsFrom : IUnitConditions<TConditionsFrom>
            where TConditionsTo : IUnitConditions<TConditionsTo>
        {
            return ConvertUsingIdealGasLaw<double, TConditionsFrom, TConditionsTo>(flow, conditions);
        }

        /// <summary>
        /// Converts a volume flow from one set of conditions to another using the ideal gas law.
        /// </summary>
        /// <typeparam name="TValue">The numeric type of the flow value.</typeparam>
        /// <typeparam name="TConditionsFrom">The source conditions.</typeparam>
        /// <typeparam name="TConditionsTo">The target conditions.</typeparam>
        /// <param name="flow">The flow to convert.</param>
        /// <param name="conditionsToken">A non-null type token for <typeparamref name="TConditionsTo"/>. Conditions are static properties of the condition type.</param>
        /// <returns>The flow expressed at the target conditions.</returns>
        public static VolumeFlow<TValue, TConditionsTo> ConvertUsingIdealGasLaw<TValue, TConditionsFrom, TConditionsTo>(this VolumeFlow<TValue, TConditionsFrom> flow, TConditionsTo conditionsToken)
            where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
            where TConditionsFrom : IUnitConditions<TConditionsFrom>
            where TConditionsTo : IUnitConditions<TConditionsTo>
        {
            if (conditionsToken is null)
            {
                throw new ArgumentNullException(nameof(conditionsToken));
            }

            var ratio = UnitConditions.GetGasVolumeRatio<TValue, TConditionsFrom, TConditionsTo>();
            return VolumeFlow<TValue, TConditionsTo>.Of(
                flow.Value * ratio,
                VolumeFlowUnit<TConditionsTo>.GetOrCreate(flow.Unit.BaseForm));
        }
    }
}
