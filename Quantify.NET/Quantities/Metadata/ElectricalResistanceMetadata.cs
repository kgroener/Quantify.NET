using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Quantify.NET.Attributes;
using Quantify.NET.Extensions;
using Quantify.NET.Quantities.Metadata.Base;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities.Metadata
{
    [UnitDefinition("Ω", "Ohm", AllowPrefixes = true)]
    [UnitDefinition("ohm", "Ohm", Alias = "Ω", AllowPrefixes = true)]
    [UnitDefinitionFromComposition(typeof(ElectricPotential), 1, typeof(ElectricCurrent), -1)]
    internal class ElectricalResistanceMetadata : QuantityMetadataBase<ElectricalResistance, ElectricalResistanceUnit, ElectricalResistanceMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            c =>  c.ElectricPotential() / c.ElectricCurrent()
        };

        public override ElectricalResistanceUnit SI => ElectricalResistanceUnit.Ohm;

        public override ElectricalResistance CreateQuantity(double value, string unit)
        {
            return new ElectricalResistance(value, (ElectricalResistanceUnit)unit);
        }
    }
}