using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using System.Numerics;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Centrifugal force is a fictitious force that appears to act on an object moving in a circular path.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct CentrifugalForce : IQuantity<CentrifugalForce, double, CentrifugalForceUnit>
    {
    }

    /// <summary>
    /// Centrifugal force is a fictitious force that appears to act on an object moving in a circular path.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct CentrifugalForce<TValue> : IQuantity<CentrifugalForce<TValue>, TValue, CentrifugalForceUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
    }
}
