using Apocalibs.Units.Metadata.Models;
using Apocalibs.Units.Quantities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Apocalibs.Units.Metadata.SI
{
    internal class AmountOfSubstanceMetadata : QuantityMetadataBase<AmountOfSubstance, AmountOfSubstanceMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.AmountOfSubstance
        };

        public override SIDimensions Dimensions => new SIDimensions { AmountOfSubstance = 1 };

        public override string SI => "mol";

        protected override Dictionary<string, Lazy<UnitDefinition>> ConfigureUnits()
        {
            return new Dictionary<string, Lazy<UnitDefinition>>
            {
                {"mol", new Lazy<UnitDefinition>(() => new UnitDefinition("mole", v => v, si => si, UnitMetadataFlags.SI))},
                {
                    "particles",
                    new Lazy<UnitDefinition>(() => new UnitDefinition("particles", v => v / 6.02214076E+23, si => si * 6.02214076E+23, UnitMetadataFlags.NoPrefixAllowed))
                },
                {"lb-mol", new Lazy<UnitDefinition>(() => new UnitDefinition("pound-mole", v => v * 453.59237, si => si / 453.59237, UnitMetadataFlags.Imperial))}
            };
        }
    }
}