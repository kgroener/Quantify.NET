using Apocalibs.Units.Metadata.Models;
using Apocalibs.Units.Quantities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Apocalibs.Units.Metadata.SI
{
    internal class AmountOfSubstanceMetadata : QuantityMetadataBase<AmountOfSubstance, AmountOfSubstanceMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => Array.Empty<Expression<Func<QuantityContainer, double>>>();

        public override SIDimensions Dimensions => new SIDimensions { AmountOfSubstance = 1 };

        public override string SI => "mol";

        protected override Dictionary<string, Lazy<UnitDefinition>> ConfigureUnits()
        {
            return new Dictionary<string, Lazy<UnitDefinition>>
            {
                {"mol", new Lazy<UnitDefinition>(() => new UnitDefinition("mole", 1, flags: UnitMetadataFlags.SI))},
                {"particles", new Lazy<UnitDefinition>(() => new UnitDefinition("particles", 1 / 6.02214076E+23, flags: UnitMetadataFlags.NoPrefixAllowed))                },
                {"lb-mol", new Lazy<UnitDefinition>(() => new UnitDefinition("pound-mole", 453.59237, flags: UnitMetadataFlags.Imperial))}
            };
        }
    }
}