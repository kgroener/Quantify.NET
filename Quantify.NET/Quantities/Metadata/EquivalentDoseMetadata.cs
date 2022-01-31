using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Quantify.NET.Attributes;
using Quantify.NET.Extensions;
using Quantify.NET.Quantities.Metadata.Base;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities.Metadata
{
    [UnitDefinition("Sv", "sievert")]
    [UnitDefinition("rem", "röntgen equivalent man", Factor = 0.01)]
    [UnitDefinitionFromComposition(typeof(Energy), 1, typeof(Mass), -1)]
    internal class EquivalentDoseMetadata : QuantityMetadataBase<EquivalentDose, EquivalentDoseUnit, EquivalentDoseMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            c => c.Energy() / c.Mass()
        };
        public override EquivalentDoseUnit SI => EquivalentDoseUnit.Sievert;
        public override EquivalentDose CreateQuantity(double value, string unit)
        {
            return new EquivalentDose(value, (EquivalentDoseUnit)unit);
        }
    }
}
