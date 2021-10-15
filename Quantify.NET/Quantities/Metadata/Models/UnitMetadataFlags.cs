using System;

namespace Quantify.NET.Quantities.Metadata.Models
{
    [Flags]
    public enum UnitMetadataFlags
    {
        None = 0,
        SI = 1,
        NoPrefixAllowed = 2,
        IsComposedOfMultipleBaseUnits = 4,
        AmericanNotation = 8
    }
}