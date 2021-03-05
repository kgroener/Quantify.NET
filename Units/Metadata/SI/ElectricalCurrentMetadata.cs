using Apocalibs.Units.Metadata.Models;
using Apocalibs.Units.Quantities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Apocalibs.Units.Metadata.SI
{
    internal class ElectricalCurrentMetadata : QuantityMetadataBase<ElectricalCurrent, ElectricalCurrentMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.ElectricalCurrent
        };

        public override SIDimensions Dimensions => new SIDimensions { ElectricalCurrent = 1 };

        public override string SI => "A";

        protected override Dictionary<string, Lazy<UnitDefinition>> ConfigureUnits()
        {
            return new Dictionary<string, Lazy<UnitDefinition>>
            {
                {"A", new Lazy<UnitDefinition>(() => new UnitDefinition("ampere", v => v, si => si, UnitMetadataFlags.SI))}
            };
        }
    }
}