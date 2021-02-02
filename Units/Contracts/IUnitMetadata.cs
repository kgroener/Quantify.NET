using System.Collections.Generic;
using Apocalibs.Units.Models;

namespace Apocalibs.Units.Contracts
{
    internal interface IUnitMetadata
    {
        string CompoundExpression { get; }
        IUnitMetadata[] Compounds { get; }

        string SI { get; }

        IReadOnlyDictionary<string, UnitDefinition> Units { get; }
    }
}