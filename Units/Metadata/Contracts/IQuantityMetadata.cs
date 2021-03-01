using System;
using System.Collections.Generic;
using Apocalibs.Units.Metadata.Models;

namespace Apocalibs.Units.Metadata.Contracts
{
    internal interface IQuantityMetadata
    {
        SIDimensions Dimensions { get; }

        string SI { get; }

        IReadOnlyDictionary<string, Lazy<UnitDefinition>> Units { get; }
    }
}