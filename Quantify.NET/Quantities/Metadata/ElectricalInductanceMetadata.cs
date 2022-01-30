using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Quantify.NET.Attributes;
using Quantify.NET.Extensions;
using Quantify.NET.Quantities.Metadata.Base;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities.Metadata
{
    [UnitDefinition("H", "henry")]
    [UnitDefinitionFromComposition(typeof(MagneticFlux), 1, typeof(ElectricCurrent), -1)]
    internal class ElectricalInductanceMetadata : QuantityMetadataBase<ElectricalInductance, ElectricalInductanceUnit, ElectricalInductanceMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            c => c.MagneticFlux() / c.ElectricCurrent()
        };

        public override ElectricalInductanceUnit SI => ElectricalInductanceUnit.Henry;

        public override ElectricalInductance CreateQuantity(double value, string unit)
        {
            return new ElectricalInductance(value, (ElectricalInductanceUnit)unit);
        }
    }
}