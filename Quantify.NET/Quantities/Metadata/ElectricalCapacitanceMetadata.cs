using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Quantify.NET.Attributes;
using Quantify.NET.Extensions;
using Quantify.NET.Quantities.Metadata.Base;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities.Metadata
{
    [UnitDefinition("F", "farad", AllowPrefixes = true)]
    [UnitDefinitionFromComposition(typeof(ElectricCharge), 1, typeof(ElectricPotential), -1)]
    internal class ElectricalCapacitanceMetadata : QuantityMetadataBase<ElectricalCapacitance, ElectricalCapacitanceUnit, ElectricalCapacitanceMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            c => c.ElectricCharge() / c.ElectricPotential()
        };

        public override ElectricalCapacitanceUnit SI => ElectricalCapacitanceUnit.Farad;

        public override ElectricalCapacitance CreateQuantity(double value, string unit)
        {
            return new ElectricalCapacitance(value, (ElectricalCapacitanceUnit)unit);
        }
    }
}