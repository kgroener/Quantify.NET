using Quantify.NET.Quantities.Metadata.Base;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Attributes;
using Quantify.NET.Extensions;

namespace Quantify.NET.Quantities.Metadata
{
    [UnitDefinitionFromComposition(typeof(ElectricalInductance), 1, typeof(Length), -1)]
    internal class PermeabilityMetadata : QuantityMetadataBase<Permeability, PermeabilityUnit, PermeabilityMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[] {
            c => c.ElectricalInductance() / c.Length()
        };

        public override PermeabilityUnit SI => PermeabilityUnit.Henry.Per.Meter;

        public override Permeability CreateQuantity(double value, string unit)
        {
            return new Permeability(value, PermeabilityUnit.Parse(unit));
        }
    }
}