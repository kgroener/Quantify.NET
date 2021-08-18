using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Metadata.Base;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities.Metadata
{
    [UnitDefinition("cd", "candela", AllowPrefixes = true)]
    internal class LuminousIntensityMetadata : QuantityMetadataBase<LuminousIntensity, LuminousIntensityUnit, LuminousIntensityMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => Array.Empty<Expression<Func<QuantityContainer, double>>>();

        public override LuminousIntensityUnit SI => LuminousIntensityUnit.Candela;

        public override LuminousIntensity CreateQuantity(double value, string unit)
        {
            return new LuminousIntensity(value, (LuminousIntensityUnit)unit);
        }
    }
}