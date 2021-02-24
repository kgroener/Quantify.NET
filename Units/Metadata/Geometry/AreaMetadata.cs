using Apocalibs.Units.Metadata.Contracts;
using Apocalibs.Units.Types.Metadata.Models;
using Apocalibs.Units.Types.SI;
using System.Collections.Generic;
using System.Linq;

namespace Apocalibs.Units.Metadata.Geometry
{
    internal class AreaMetadata : IUnitMetadata
    {
        public SIDimensions Dimensions => new SIDimensions() { Length = 2 };
        public string SI => "m^2";

        public IReadOnlyDictionary<string, UnitDefinition> Units => Length.Units.ToDictionary(
                k => $"{k}^2",
                k => new UnitDefinition($"{Length.Metadata.Units[k].FullName} squared", (v) => Length.Metadata.Units[k].ConvertToSI(Length.Metadata.Units[k].ConvertToSI(v)),
                    (si) => Length.Metadata.Units[k].ConvertFromSI(Length.Metadata.Units[k].ConvertFromSI(si)),
                    Length.Metadata.Units[k].Flags)
            );
    }
}