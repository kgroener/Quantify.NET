using System.Collections.Generic;
using System.Linq;
using Apocalibs.Units.Types.Metadata.Contracts;
using Apocalibs.Units.Types.Metadata.Models;
using Apocalibs.Units.Types.SI;

namespace Apocalibs.Units.Types.Metadata.Geometry
{
    internal class AreaMetadata : IUnitMetadata
    {
        public string SI => "m^2";

        public IReadOnlyDictionary<string, UnitDefinition> Units => Length.Units.ToDictionary(
                k => $"{k}^2",
                k => new UnitDefinition($"{Length.Metadata.Units[k].FullName} squared", (v) => Length.Metadata.Units[k].ConvertToSI(Length.Metadata.Units[k].ConvertToSI(v)),
                    (si) => Length.Metadata.Units[k].ConvertFromSI(Length.Metadata.Units[k].ConvertFromSI(si)),
                    Length.Metadata.Units[k].Flags)
            );

        public SIDimensions Dimensions => new SIDimensions() { Length = 2 };
    }
}