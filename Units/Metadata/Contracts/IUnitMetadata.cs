using Apocalibs.Units.Types.Metadata.Models;
using System.Collections.Generic;

namespace Apocalibs.Units.Metadata.Contracts
{
    internal interface IUnitMetadata
    {
        SIDimensions Dimensions { get; }

        string SI { get; }

        IReadOnlyDictionary<string, UnitDefinition> Units { get; }
    }
}