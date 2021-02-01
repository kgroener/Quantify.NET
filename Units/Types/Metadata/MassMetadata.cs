using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Apocalibs.Units.Contracts;
using Apocalibs.Units.Models;

namespace Apocalibs.Units.Types.Metadata
{
    internal class MassMetadata : IUnitMetadata
    {
        public Expression<Func<IUnitContainer, double>> CompoundExpression => c => c.UnitOf<Mass>();
        public string SI => "kg";

        public IReadOnlyDictionary<string, UnitDefinition> Units => new Dictionary<string, UnitDefinition>
        {
            {
                "g", new UnitDefinition("gram", UnitMetadataFlags.SI,
                    v => v / 1000, si => si * 1000)
            },
            {
                "t", new UnitDefinition("ton", UnitMetadataFlags.None,
                    v => v * 1000, si => si / 1000)
            },
            {
                "lb", new UnitDefinition("pound", UnitMetadataFlags.Imperial,
                    v => v * 0.45359237, si => si / 0.45359237)
            },
            {
                "oz", new UnitDefinition("ounce", UnitMetadataFlags.Imperial,
                    v => v * 0.02834952, si => si / 0.02834952)
            }
        };
    }
}