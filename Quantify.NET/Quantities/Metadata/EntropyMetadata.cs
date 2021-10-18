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
    [UnitDefinitionFromComposition(typeof(Energy), 1, typeof(Temperature), -1)]
    internal class EntropyMetadata : QuantityMetadataBase<Entropy, EntropyUnit, EntropyMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]{
            c => c.Energy() / c.Temperature()
        };

        public override EntropyUnit SI => EntropyUnit.Joule.Per.Kelvin;

        public override Entropy CreateQuantity(double value, string unit)
        {
            return new Entropy(value, EntropyUnit.Parse(unit));
        }
    }
}