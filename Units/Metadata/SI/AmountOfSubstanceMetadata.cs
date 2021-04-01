using Apocalibs.Units.Attributes;
using Apocalibs.Units.Metadata.Models;
using Apocalibs.Units.Quantities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Apocalibs.Units.Metadata.SI
{
    [UnitDefinition("mol", "mole", AllowPrefixes = true)]
    [UnitDefinition("lb-mol", "pound-mole", Factor = 453.59237)]
    internal class AmountOfSubstanceMetadata : QuantityMetadataBase<AmountOfSubstance, AmountOfSubstanceUnit, AmountOfSubstanceMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => Array.Empty<Expression<Func<QuantityContainer, double>>>();

        public override SIDimensions Dimensions => new SIDimensions { AmountOfSubstance = 1 };

        public override string SI => "mol";

        public override AmountOfSubstance CreateQuantity(double value, string unit)
        {
            return new AmountOfSubstance(value, (AmountOfSubstanceUnit)unit);
        }
    }
}