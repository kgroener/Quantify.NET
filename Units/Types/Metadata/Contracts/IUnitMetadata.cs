using System.Collections.Generic;
using Apocalibs.Units.Types.Metadata.Models;

namespace Apocalibs.Units.Types.Metadata.Contracts
{
    internal interface IUnitMetadata
    {
        string Dimension { get; }
        IUnitMetadata[] DimensionCompounds { get; }

        string SI { get; }

        IReadOnlyDictionary<string, UnitDefinition> Units { get; }
    }
}