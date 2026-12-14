using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using System.Numerics;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Represents the quantity of time, a measure of the duration of events and the intervals between them. The SI unit is the second (s).
    /// </summary>
    [GeneratedQuantity(ParsePriority = 1)]
    public readonly partial struct Time : IQuantity<Time, double, TimeUnit>
    {

    }

    /// <summary>
    /// Represents the quantity of time, a measure of the duration of events and the intervals between them. The SI unit is the second (s).
    /// </summary>
    [GeneratedQuantity(ParsePriority = 1)]
    public readonly partial struct Time<TValue> : IQuantity<Time<TValue>, TValue, TimeUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
        
    }
}
