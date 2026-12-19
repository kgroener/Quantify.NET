using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;
using System;
using System.Collections.Generic;
using System.Text;

namespace Quantify.NET.Extensions
{
    /// <summary>
    /// Extensions for quantities.
    /// </summary>
    public static class QuantityExtensions
    {
        /// <summary>
        /// Converts a volume flow from one set of conditions to another set of conditions using the ideal gas law.
        /// </summary>
        /// <typeparam name="TConditionsFrom"></typeparam>
        /// <typeparam name="TConditionsTo"></typeparam>
        /// <param name="flow"></param>
        /// <param name="conditions"></param>
        /// <returns></returns>
        public static VolumeFlow<double, TConditionsTo> ToConditions<TConditionsFrom, TConditionsTo>(this VolumeFlow<double, TConditionsFrom> flow, TConditionsTo conditions)
            where TConditionsFrom : IUnitConditions<TConditionsFrom>
            where TConditionsTo : IUnitConditions<TConditionsTo>
        {
            var ratio = UnitConditions.GetVolumeRatio<TConditionsFrom, TConditionsTo>();
            return new VolumeFlow<double, TConditionsTo>(flow.Value * ratio, VolumeFlowUnit<TConditionsTo>.GetOrCreate(flow.Unit.BaseForm));
        }
    }
}
