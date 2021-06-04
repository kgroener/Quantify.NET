using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Quantify.NET.Attributes;
using Quantify.NET.Metadata.Base;
using Quantify.NET.Metadata.Models;
using Quantify.NET.Quantities;

namespace Quantify.NET.Metadata
{
    [UnitDefinition("Gy", "Gray", AllowPrefixes = true)]
    [UnitDefinition("rad", "Rad", AllowPrefixes = true, Factor = 0.01)]
    [UnitDefinitionFromComposition(typeof(Energy), 1, typeof(Mass), -1)]

    internal class AbsorbedDoseMetadata : QuantityMetadataBase<AbsorbedDose, AbsorbedDoseUnit, AbsorbedDoseMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            c => c.Energy / c.Mass
        };

        public override AbsorbedDoseUnit SI => AbsorbedDoseUnit.Gray;
        public override AbsorbedDose CreateQuantity(double value, string unit)
        {
            return new AbsorbedDose(value, AbsorbedDoseUnit.FromUnit(unit));
        }
    }
}
