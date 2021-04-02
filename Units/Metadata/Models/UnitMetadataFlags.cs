using System;

namespace Apocalibs.Units.Metadata.Models
{
    [Flags]
    public enum UnitMetadataFlags
    {
        None = 0,
        SI = 1,
        Imperial = 2,
        Maritime = 4,
        NoPrefixAllowed = 8,
        IsComposedOfMultipleBaseUnits = 16,
        AmericanNotation = 32
    }
}