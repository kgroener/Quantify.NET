using System;

namespace Apocalibs.Units.Types.Metadata.Models
{
    [Flags]
    internal enum UnitMetadataFlags
    {
        None = 0,
        SI = 1,
        Imperial = 2,
        Maritime = 4,
        NoPrefixAllowed = 8,
        IsComposedOfMultipleBaseUnits = 16
    }
}