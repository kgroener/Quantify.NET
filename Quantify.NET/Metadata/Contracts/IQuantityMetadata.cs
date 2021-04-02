using Quantify.NET.Contracts;
using Quantify.NET.Metadata.Models;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Quantify.NET.Metadata.Contracts
{
    internal interface IQuantityMetadata
    {
        IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions { get; }
        SIDimensions Dimensions { get; }
        string SI { get; }
        IReadOnlyDictionary<string, Lazy<UnitDefinition>> Units { get; }

        IQuantity Create(double value, string unit);

        string FormatUnitAbbreviation(string unit, string format = null);
        string FormatUnitAbbreviation(string unit, UnitMetadataFlags flags, string format = null);
        string FormatUnitName(string name, UnitMetadataFlags flags, string format = null);
    }
}