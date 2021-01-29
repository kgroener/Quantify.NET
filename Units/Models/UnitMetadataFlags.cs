using System;

namespace Apocalibs.Units.Models
{
    [Flags]
    internal enum UnitMetadataFlags
    {
        None = 0,
        SI = 1,
        PrefixesAllowed = 2,
        Imperial = 4,
        Maritime = 4,
    }
}