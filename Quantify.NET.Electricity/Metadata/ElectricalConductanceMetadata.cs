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
    [UnitDefinition("S", "siemens", AllowPrefixes = true)]
    [UnitDefinition("℧", "mho", AllowPrefixes = true)]
    [UnitDefinition("mho", "mho", AllowPrefixes = true)]
    [UnitDefinitionFromComposition(typeof(ElectricCurrent), 1, typeof(ElectricPotential), -1)]
    internal class ElectricalConductanceMetadata : QuantityMetadataBase<ElectricalConductance, ElectricalConductanceUnit, ElectricalConductanceMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            c => c.ElectricCurrent() / c.ElectricPotential()
        };

        public override ElectricalConductanceUnit SI => ElectricalConductanceUnit.Siemens;

        public override ElectricalConductance CreateQuantity(double value, string unit)
        {
            return new ElectricalConductance(value, (ElectricalConductanceUnit)unit);
        }
    }
}