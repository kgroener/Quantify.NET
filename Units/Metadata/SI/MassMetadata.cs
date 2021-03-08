using Apocalibs.Units.Metadata.Models;
using Apocalibs.Units.Quantities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Apocalibs.Units.Metadata.SI
{
    internal class MassMetadata : QuantityMetadataBase<Mass, MassMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => Array.Empty<Expression<Func<QuantityContainer, double>>>();

        public override SIDimensions Dimensions => new SIDimensions { Mass = 1 };
        public override string SI => "kg";

        protected override Dictionary<string, Lazy<UnitDefinition>> ConfigureUnits()
        {
            return new Dictionary<string, Lazy<UnitDefinition>>
            {
                { "g", new Lazy<UnitDefinition>(() => new UnitDefinition("gram", 1E-3, flags: UnitMetadataFlags.SI)) },
                { "t", new Lazy<UnitDefinition>(() => new UnitDefinition("ton", 1000)) },
                { "lb", new Lazy<UnitDefinition>(() => new UnitDefinition("pound", 0.45359237, flags: UnitMetadataFlags.Imperial)) },
                { "oz", new Lazy<UnitDefinition>(() => new UnitDefinition("ounce", 0.02834952, flags: UnitMetadataFlags.Imperial)) }
            };
        }
    }
}