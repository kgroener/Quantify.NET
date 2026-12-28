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
        /// <returns>The flow expressed at the target conditions.</returns>
        public static VolumeFlow<double, TConditionsTo> ConvertUsingIdealGasLaw<TConditionsFrom, TConditionsTo>(this VolumeFlow<double, TConditionsFrom> flow)
            where TConditionsFrom : IUnitConditions<TConditionsFrom>
            where TConditionsTo : IUnitConditions<TConditionsTo>
        {
            return ConvertUsingIdealGasLaw<double, TConditionsFrom, TConditionsTo>(flow);
        }

        /// <summary>
        /// Converts a volume flow from one set of conditions to another using the ideal gas law.
        /// </summary>
        /// <typeparam name="TValue">The numeric type of the flow value.</typeparam>
        /// <typeparam name="TConditionsFrom">The source conditions.</typeparam>
        /// <typeparam name="TConditionsTo">The target conditions.</typeparam>
        /// <param name="flow">The flow to convert.</param>
        /// <returns>The flow expressed at the target conditions.</returns>
        public static VolumeFlow<TValue, TConditionsTo> ConvertUsingIdealGasLaw<TValue, TConditionsFrom, TConditionsTo>(this VolumeFlow<TValue, TConditionsFrom> flow)
            where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
            where TConditionsFrom : IUnitConditions<TConditionsFrom>
            where TConditionsTo : IUnitConditions<TConditionsTo>
        {
            var ratio = UnitConditions.GetGasVolumeRatio<TValue, TConditionsFrom, TConditionsTo>();
            return VolumeFlow<TValue, TConditionsTo>.Of(
                flow.Value * ratio,
                VolumeFlowUnit<TConditionsTo>.GetOrCreate(flow.Unit.BaseForm));
        }

        /// <summary>
        /// Converts a double-precision volume flow from one set of conditions to another using the ideal gas law.
        /// </summary>
        /// <typeparam name="TConditionsFrom">The source conditions.</typeparam>
        /// <typeparam name="TConditionsTo">The target conditions.</typeparam>
        /// <param name="volume">The volume to convert.</param>
        /// <returns>The volume expressed at the target conditions.</returns>
        public static Volume<double, TConditionsTo> ConvertUsingIdealGasLaw<TConditionsFrom, TConditionsTo>(this Volume<double, TConditionsFrom> volume)
            where TConditionsFrom : IUnitConditions<TConditionsFrom>
            where TConditionsTo : IUnitConditions<TConditionsTo>
        {
            return ConvertUsingIdealGasLaw<double, TConditionsFrom, TConditionsTo>(volume);
        }

        /// <summary>
        /// Converts a volume from one set of conditions to another using the ideal gas law.
        /// </summary>
        /// <typeparam name="TValue"></typeparam>
        /// <typeparam name="TConditionsFrom"></typeparam>
        /// <typeparam name="TConditionsTo"></typeparam>
        /// <param name="volume">The volume at the source conditions to convert.</param>
        /// <returns>The volume expressed at the target conditions.</returns>
        public static Volume<TValue, TConditionsTo> ConvertUsingIdealGasLaw<TValue, TConditionsFrom, TConditionsTo>(this Volume<TValue, TConditionsFrom> volume)
            where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
            where TConditionsFrom : IUnitConditions<TConditionsFrom>
            where TConditionsTo : IUnitConditions<TConditionsTo>
        {
            var ratio = UnitConditions.GetGasVolumeRatio<TValue, TConditionsFrom, TConditionsTo>();
            return Volume<TValue, TConditionsTo>.Of(
                volume.Value * ratio,
                VolumeUnit<TConditionsTo>.GetOrCreate(volume.Unit.BaseForm));
        }

        /// <summary>
        /// Converts a volume from normal conditions to another set of conditions using the ideal gas law.
        /// </summary>
        /// <typeparam name="TValue"></typeparam>
        /// <typeparam name="TConditionsTo"></typeparam>
        /// <param name="volume"></param>
        /// <returns></returns>
        public static Volume<TValue, TConditionsTo> ConvertUsingIdealGasLaw<TValue, TConditionsTo>(this NormalVolume<TValue> volume)
            where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
            where TConditionsTo : IUnitConditions<TConditionsTo>
        {
            var ratio = UnitConditions.GetGasVolumeRatio<TValue, NormalConditions, TConditionsTo>();
            return Volume<TValue, TConditionsTo>.Of(
                volume.Value * ratio,
                VolumeUnit<TConditionsTo>.GetOrCreate(volume.Unit.BaseForm));
        }

        /// <summary>
        /// Converts a volume from standard conditions to another set of conditions using the ideal gas law.
        /// </summary>
        /// <typeparam name="TValue"></typeparam>
        /// <typeparam name="TConditionsTo"></typeparam>
        /// <param name="volume"></param>
        /// <returns></returns>
        public static Volume<TValue, TConditionsTo> ConvertUsingIdealGasLaw<TValue, TConditionsTo>(this StandardVolume<TValue> volume)
            where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
            where TConditionsTo : IUnitConditions<TConditionsTo>
        {
            var ratio = UnitConditions.GetGasVolumeRatio<TValue, StandardConditions, TConditionsTo>();
            return Volume<TValue, TConditionsTo>.Of(
                volume.Value * ratio,
                VolumeUnit<TConditionsTo>.GetOrCreate(volume.Unit.BaseForm));
        }
    }
}
