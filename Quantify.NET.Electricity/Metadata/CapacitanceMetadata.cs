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
    [UnitDefinition("F", "farad", AllowPrefixes = true)]
    [UnitDefinitionFromComposition(typeof(ElectricCharge), 1, typeof(ElectricPotential), -1)]
    internal class CapacitanceMetadata : QuantityMetadataBase<Capacitance, CapacitanceUnit, CapacitanceMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            c => c.ElectricCharge() / c.ElectricPotential()
        };

        public override CapacitanceUnit SI => CapacitanceUnit.Farad;

        public override Capacitance CreateQuantity(double value, string unit)
        {
            return new Capacitance(value, (CapacitanceUnit)unit);
        }
    }
}
