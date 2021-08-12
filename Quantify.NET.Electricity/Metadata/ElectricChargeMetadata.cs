using Quantify.NET.Attributes;
using Quantify.NET.Metadata.Models;
using Quantify.NET.Quantities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using Quantify.NET.Quantities.Metadata.Base;

namespace Quantify.NET.Metadata
{
    [UnitDefinition("C", "coulomb")]
    [UnitDefinition("faraday", "faraday", Factor = 96485.3399)]
    [UnitDefinition("e", "elementary charge", Factor = 1.602176634E-19)]
    [UnitDefinitionFromComposition(typeof(ElectricCurrent), 1, typeof(Time), 1)]
    internal class ElectricChargeMetadata : QuantityMetadataBase<ElectricCharge, ElectricChargeUnit, ElectricChargeMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            c => c.ElectricCurrent * c.Time
        };

        public override ElectricChargeUnit SI => ElectricChargeUnit.Coulomb;

        public override ElectricCharge CreateQuantity(double value, string unit)
        {
            return new ElectricCharge(value, (ElectricChargeUnit)unit);
        }
    }
}
