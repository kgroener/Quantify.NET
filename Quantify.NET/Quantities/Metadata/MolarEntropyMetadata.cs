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
    [UnitDefinitionFromComposition(typeof(Entropy), 1, typeof(AmountOfSubstance), 1)]
    internal class MolarEntropyMetadata : QuantityMetadataBase<MolarEntropy, MolarEntropyUnit, MolarEntropyMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.Entropy() * c.AmountOfSubstance()
        };

        public override MolarEntropyUnit SI => MolarEntropyUnit.Joule.Per.Kelvin.Mole;

        public override MolarEntropy CreateQuantity(double value, string unit)
        {
            return new MolarEntropy(value, (MolarEntropyUnit)unit);
        }
    }
}