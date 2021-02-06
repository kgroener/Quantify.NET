using System.Collections.Generic;
using Apocalibs.Units.Types.Metadata.Models;

namespace Apocalibs.Units.Contracts
{
    internal interface IUnitMetadata
    {
        string Dimension { get; }
        IUnitMetadata[] DimensionCompounds { get; }

        string SI { get; }

        IReadOnlyDictionary<string, UnitDefinition> Units { get; }
    }
}