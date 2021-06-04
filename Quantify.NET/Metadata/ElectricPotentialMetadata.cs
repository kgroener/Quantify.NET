using Quantify.NET.Attributes;
using Quantify.NET.Metadata.Base;
using Quantify.NET.Metadata.Models;
using Quantify.NET.Quantities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Quantify.NET.Metadata
{
    [UnitDefinition("V", "Volt", AllowPrefixes = true)]
    [UnitDefinitionFromComposition(typeof(Energy), 1, typeof(ElectricalCharge), -1)]
    internal class ElectricPotentialMetadata : QuantityMetadataBase<ElectricPotential, ElectricPotentialUnit, ElectricPotentialMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            c => c.Energy / c.ElectricalCharge
        };

        public override ElectricPotentialUnit SI => ElectricPotentialUnit.Volt;

        public override ElectricPotential CreateQuantity(double value, string unit)
        {
            return new ElectricPotential(value, (ElectricPotentialUnit)unit);
        }
    }
}
