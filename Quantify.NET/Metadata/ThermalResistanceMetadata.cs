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
    [UnitDefinitionFromComposition(typeof(Temperature), 1, typeof(Power), -1)]
    internal class ThermalResistanceMetadata : QuantityMetadataBase<ThermalResistance, ThermalResistanceUnit, ThermalResistanceMetadata>
    {
        public override IEnumerable<System.Linq.Expressions.Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            c => c.Temperature / c.Power
        };

        public override ThermalResistanceUnit SI => ThermalResistanceUnit.KelvinPerWatt;

        public override ThermalResistance CreateQuantity(double value, string unit)
        {
            return new ThermalResistance(value, ThermalResistanceUnit.FromUnit(unit));
        }
    }
}
