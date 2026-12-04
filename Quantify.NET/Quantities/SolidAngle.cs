using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using System.Numerics;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// In geometry, a solid angle is a measure of the amount of the field of view from some particular point that a given object covers. That is, it is a measure of how large the object appears to an observer looking from that point. 
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct SolidAngle : IQuantity<SolidAngle, double, SolidAngleUnit>
    {
    }

    /// <summary>
    /// In geometry, a solid angle is a measure of the amount of the field of view from some particular point that a given object covers. That is, it is a measure of how large the object appears to an observer looking from that point. 
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct SolidAngle<TValue> : IQuantity<SolidAngle<TValue>, TValue, SolidAngleUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
    }
}
