using Quantify.NET.Attributes;
using Quantify.NET.Metadata.Base;
using Quantify.NET.Metadata.Models;
using Quantify.NET.Quantities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Quantify.NET.Metadata
{
    [UnitDefinition("C", "coulomb")]
    [UnitDefinition("faraday", "faraday", Factor = 96485.3399)]
    [UnitDefinition("e", "elementary charge", Factor = 1.602176634E-19)]
    [UnitDefinitionFromComposition(typeof(ElectricalCurrent), 1, typeof(Time), 1)]
    internal class ElectricalChargeMetadata : QuantityMetadataBase<ElectricalCharge, ElectricalChargeUnit, ElectricalChargeMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            c => c.ElectricalCurrent * c.Time
        };

        public override ElectricalChargeUnit SI => ElectricalChargeUnit.Coulomb;

        public override ElectricalCharge CreateQuantity(double value, string unit)
        {
            return new ElectricalCharge(value, (ElectricalChargeUnit)unit);
        }
    }
}
