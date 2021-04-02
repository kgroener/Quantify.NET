using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Quantify.NET.Attributes;
using Quantify.NET.Metadata.Base;
using Quantify.NET.Metadata.Models;
using Quantify.NET.Quantities;

namespace Quantify.NET.Metadata.SI
{
    [UnitDefinition("cd", "candela", AllowPrefixes = true)]
    internal class LuminousIntensityMetadata : QuantityMetadataBase<LuminousIntensity, LuminousIntensityUnit, LuminousIntensityMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => Array.Empty<Expression<Func<QuantityContainer, double>>>();

        public override SIDimensions Dimensions => new SIDimensions { LuminousIntensity = 1 };

        public override string SI => "cd";

        public override LuminousIntensity CreateQuantity(double value, string unit)
        {
            return new LuminousIntensity(value, (LuminousIntensityUnit)unit);
        }
    }
}