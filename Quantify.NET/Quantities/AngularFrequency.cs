using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Angular frequency is the change of an angle per unit of time.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct AngularFrequency : IQuantity<AngularFrequency, double, AngularFrequencyUnit>
    {
        /// <summary>
        /// Converts the angular frequency to ordinary frequency.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        public Frequency ToFrequency()
        {
            if (Unit.TryGetComponents(out AngleUnit? angle, out TimeUnit? time))
            {
                return Frequency.Of(Value / angle.FactorToBase, FrequencyUnit.CreateFrom(time));
            }

            if (FrequencyUnit.TryParse(Unit.Abbreviation, null, out var frequencyUnit))
            {
                return Frequency.Of(Value * frequencyUnit.FactorToBase / Unit.FactorToBase, frequencyUnit);
            }

            throw new InvalidOperationException($"Cannot convert {Unit} to Frequency");
        }
    }
}
