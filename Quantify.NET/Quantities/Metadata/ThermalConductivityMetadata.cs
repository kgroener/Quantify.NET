using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Quantify.NET.Attributes;
using Quantify.NET.Extensions;
using Quantify.NET.Quantities.Metadata.Base;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities.Metadata
{
    [UnitDefinitionFromComposition(typeof(Power), 1, typeof(Length), -1, typeof(Temperature), -1)]
    internal class ThermalConductivityMetadata : QuantityMetadataBase<ThermalConductivity, ThermalConductivityUnit, ThermalConductivityMetadata>
    {
        public override IEnumerable<System.Linq.Expressions.Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            c => c.Power() * (c.Length()^-1) *  (c.Temperature()^-1)
        };

        public override ThermalConductivityUnit SI => ThermalConductivityUnit.Watt.Per.Meter.Kelvin;

        public override ThermalConductivity CreateQuantity(double value, string unit)
        {
            return new ThermalConductivity(value, (ThermalConductivityUnit)unit);
        }
    }
}
