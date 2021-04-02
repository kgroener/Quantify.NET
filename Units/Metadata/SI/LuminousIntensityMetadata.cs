using Apocalibs.Units.Attributes;
using Apocalibs.Units.Metadata.Models;
using Apocalibs.Units.Quantities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Apocalibs.Units.Metadata.SI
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