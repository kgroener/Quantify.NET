using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Metadata.Base;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities.Metadata
{
    [UnitDefinition("mol", "mole", AllowPrefixes = true)]
    [UnitDefinition("lb-mol", "pound-mole", Factor = 453.59237)]
    internal class AmountOfSubstanceMetadata : QuantityMetadataBase<AmountOfSubstance, AmountOfSubstanceUnit, AmountOfSubstanceMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => Array.Empty<Expression<Func<QuantityContainer, double>>>();

        public override AmountOfSubstanceUnit SI => AmountOfSubstanceUnit.Mole;

        public override AmountOfSubstance CreateQuantity(double value, string unit)
        {
            return new AmountOfSubstance(value, (AmountOfSubstanceUnit)unit);
        }
    }
}