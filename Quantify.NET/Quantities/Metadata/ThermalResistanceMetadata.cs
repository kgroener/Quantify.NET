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
    [UnitDefinitionFromComposition(typeof(Temperature), 1, typeof(Power), -1)]
    internal class ThermalResistanceMetadata : QuantityMetadataBase<ThermalResistance, ThermalResistanceUnit, ThermalResistanceMetadata>
    {
        public override IEnumerable<System.Linq.Expressions.Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            c => c.Temperature() / c.Power()
        };

        public override ThermalResistanceUnit SI => ThermalResistanceUnit.Kelvin.Per.Watt;

        public override ThermalResistance CreateQuantity(double value, string unit)
        {
            return new ThermalResistance(value, (ThermalResistanceUnit)unit);
        }
    }
}
