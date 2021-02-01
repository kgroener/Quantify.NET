using Apocalibs.Units.Contracts;
using Apocalibs.Units.Models;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Apocalibs.Units.Types.Metadata
{
    internal class TimeMetadata : IUnitMetadata
    {
        public Expression<Func<IUnitContainer, double>> CompoundExpression => (c) => c.UnitOf<Time>();

        public string SI => "s";

        public IReadOnlyDictionary<string, UnitDefinition> Units => new Dictionary<string, UnitDefinition>()
        {
            { "s", new UnitDefinition("seconds", UnitMetadataFlags.SI, (v) => v, (si) => si) },
            { "min", new UnitDefinition("minutes", UnitMetadataFlags.SI, (v) => v*60, (si) => si/60) },
            { "h", new UnitDefinition("hours", UnitMetadataFlags.SI, (v) => v*3600, (si) => si/3600) },
            { "d", new UnitDefinition("days", UnitMetadataFlags.SI, (v) => v*86400, (si) => si/86400) },
            { "wk", new UnitDefinition("weeks", UnitMetadataFlags.SI, (v) => v*604800, (si) => si/604800) },
            { "m", new UnitDefinition("months", UnitMetadataFlags.SI, (v) => v*2628000, (si) => si/2628000 ) },
            { "yr", new UnitDefinition("years", UnitMetadataFlags.SI, (v) => v*31536000, (si) => si/31536000) },
            { "fn", new UnitDefinition("fortnight", UnitMetadataFlags.SI, (v) => v*1209600, (si) => si/1209600) },
            { "planck", new UnitDefinition("planck time", UnitMetadataFlags.SI, (v) => v/5.391247E-44, (si) => si*5.391247E-44) },
            { "century", new UnitDefinition("century", UnitMetadataFlags.SI, (v) => v*3153600000, (si) => si/3153600000) },
        };
    }
}