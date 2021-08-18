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
    [UnitDefinitionFromComposition(typeof(Area), 1, typeof(Temperature), 1, typeof(Power), -1)]
    internal class ThermalInsulanceMetadata : QuantityMetadataBase<ThermalInsulance, ThermalInsulanceUnit, ThermalInsulanceMetadata>
    {
        public override IEnumerable<System.Linq.Expressions.Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            c => c.Area() * c.Temperature() * (c.Power()^-1)
        };

        public override ThermalInsulanceUnit SI => ThermalInsulanceUnit.MeterSquared.Kelvin.Per.Watt;

        public override ThermalInsulance CreateQuantity(double value, string unit)
        {
            return new ThermalInsulance(value, (ThermalInsulanceUnit)unit);
        }
    }
}
