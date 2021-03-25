using Apocalibs.Units.Metadata.Models;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Apocalibs.Units.Metadata.Contracts
{
    internal interface IQuantityMetadata
    {
        IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions { get; }
        SIDimensions Dimensions { get; }
        string SI { get; }
        IReadOnlyDictionary<string, Lazy<UnitDefinition>> Units { get; }

        string FormatUnitAbbreviation(string unit);
    }
}