using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using Quantify.NET.Attributes;
using Quantify.NET.Metadata.Base;
using Quantify.NET.Metadata.Models;
using Quantify.NET.Quantities;

namespace Quantify.NET.Metadata
{
    [UnitDefinitionFromComposition(typeof(Temperature), 1, typeof(Length), 1, typeof(Power), -1)]
    internal class ThermalResistivityMetadata : QuantityMetadataBase<ThermalResistivity, ThermalResistivityUnit, ThermalResistivityMetadata>
    {
        public override IEnumerable<System.Linq.Expressions.Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            c => c.Temperature * c.Length * (c.Power^-1)
        };

        public override ThermalResistivityUnit SI => ThermalResistivityUnit.KelvinMeterPerWatt;

        public override ThermalResistivity CreateQuantity(double value, string unit)
        {
            return new ThermalResistivity(value, ThermalResistivityUnit.FromUnit(unit));
        }
    }
}
