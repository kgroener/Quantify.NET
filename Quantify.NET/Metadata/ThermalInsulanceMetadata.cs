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
    [UnitDefinitionFromComposition(typeof(Area), 1, typeof(Temperature), 1, typeof(Power), -1)]
    internal class ThermalInsulanceMetadata : QuantityMetadataBase<ThermalInsulance, ThermalInsulanceUnit, ThermalInsulanceMetadata>
    {
        public override IEnumerable<System.Linq.Expressions.Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            c => c.Area * c.Temperature * (c.Power^-1)
        };

        public override ThermalInsulanceUnit SI => ThermalInsulanceUnit.MeterSquaredKelvinPerWatt;

        public override ThermalInsulance CreateQuantity(double value, string unit)
        {
            return new ThermalInsulance(value, ThermalInsulanceUnit.FromUnit(unit));
        }
    }
}
