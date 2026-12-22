using Quantify.NET.Quantities.Units.Base.Contracts;
using System.Collections.Generic;

namespace Quantify.NET.Quantities.Units.Base
{
    /// <summary>
    /// Counts the non-metric units of a unit, used to prefer the metric reading of an ambiguous unit.
    /// </summary>
    internal static class MetricUnitCounter
    {
        /// <summary>
        /// The maximum depth of composed units to recurse into when counting the non-metric units.
        /// </summary>
        private const int MaxCompositionDepth = 8;

        /// <summary>
        /// Counts the units that are not metric (e.g. minute or hand), recursing into composed units.
        /// </summary>
        public static int CountNonMetricUnits(IUnit unit)
        {
            return CountNonMetricUnits([unit]);
        }

        /// <summary>
        /// Counts the units that are not metric (e.g. minute or hand), recursing into composed units.
        /// </summary>
        public static int CountNonMetricUnits(IReadOnlyList<IUnit> units, int depth = 0)
        {
            var count = 0;
            foreach (var unit in units)
            {
                if (unit is None)
                {
                    continue;
                }

                if (depth < MaxCompositionDepth && unit.TryGetComponents(out IReadOnlyList<IUnit>? components))
                {
                    count += CountNonMetricUnits(components, depth + 1);
                }
                else if (!unit.IsMetric)
                {
                    count++;
                }
            }

            return count;
        }
    }
}
