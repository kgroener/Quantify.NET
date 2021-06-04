using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Quantify.NET.Attributes;
using Quantify.NET.Metadata.Base;
using Quantify.NET.Metadata.Models;
using Quantify.NET.Quantities;

namespace Quantify.NET.Metadata
{
    [UnitDefinition("Sv", "sievert")]
    [UnitDefinition("rem", "röntgen equivalent man", Factor = 0.01)]
    [UnitDefinitionFromComposition(typeof(Energy), 1, typeof(Mass), -1)]
    internal class EquivalentDoseMetadata : QuantityMetadataBase<EquivalentDose, EquivalentDoseUnit, EquivalentDoseMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            c => c.Energy / c.Mass
        };
        public override EquivalentDoseUnit SI => EquivalentDoseUnit.Sievert;
        public override EquivalentDose CreateQuantity(double value, string unit)
        {
            return new EquivalentDose(value, EquivalentDoseUnit.FromUnit(unit));
        }
    }
}
