using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Quantify.NET.Attributes;
using Quantify.NET.Electricity.Units;
using Quantify.NET.Extensions;
using Quantify.NET.Electricity.Extensions;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Metadata.Base;

namespace Quantify.NET.Electricity.Metadata
{
    [UnitDefinition("V", "Volt", AllowPrefixes = true)]
    [UnitDefinitionFromComposition(typeof(Energy), 1, typeof(ElectricCharge), -1)]
    internal class ElectricPotentialMetadata : QuantityMetadataBase<ElectricPotential, ElectricPotentialUnit, ElectricPotentialMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            c => c.Energy() / c.ElectricCharge()
        };
        public override ElectricPotentialUnit SI => ElectricPotentialUnit.Volt;
        public override ElectricPotential CreateQuantity(double value, string unit)
        {
            return new ElectricPotential(value, (ElectricPotentialUnit)unit);
        }
    }
}
