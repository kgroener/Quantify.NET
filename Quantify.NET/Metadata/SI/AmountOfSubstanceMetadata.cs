using Quantify.NET.Attributes;
using Quantify.NET.Metadata.Base;
using Quantify.NET.Metadata.Models;
using Quantify.NET.Quantities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Quantify.NET.Metadata.SI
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