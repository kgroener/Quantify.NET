using System.Collections.Generic;
using Apocalibs.Units.Types.Metadata.Models;

namespace Apocalibs.Units.Types.Metadata.Contracts
{
    internal interface IUnitMetadata
    {
        SIDimensions Dimensions { get; }

        string SI { get; }

        IReadOnlyDictionary<string, UnitDefinition> Units { get; }
    }
}