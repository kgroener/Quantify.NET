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
    [UnitDefinitionFromComposition(typeof(Mass), 1, typeof(Length), -1)]
    internal class LinearDensityMetadata : QuantityMetadataBase<LinearDensity, LinearDensityUnit, LinearDensityMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[] {
            c => c.Mass() / c.Length()
        };

        public override LinearDensityUnit SI => LinearDensityUnit.Kilo.Gram.Per.Meter;

        public override LinearDensity CreateQuantity(double value, string unit)
        {
            return new LinearDensity(value, LinearDensityUnit.Parse(unit));
        }
    }
}