using Apocalibs.Units.Metadata.Models;
using Apocalibs.Units.Quantities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Apocalibs.Units.Metadata.SI
{
    internal class LuminousIntensityMetadata : QuantityMetadataBase<LuminousIntensity, LuminousIntensityMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.LuminousIntensity
        };

        public override SIDimensions Dimensions => new SIDimensions { LuminousIntensity = 1 };

        public override string SI => "cd";

        protected override Dictionary<string, Lazy<UnitDefinition>> ConfigureUnits()
        {
            return new Dictionary<string, Lazy<UnitDefinition>>
            {
                {"cd", new Lazy<UnitDefinition>(() => new UnitDefinition("candela", v => v, si => si, UnitMetadataFlags.SI))}
            };
        }
    }
}