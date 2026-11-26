using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using System.Numerics;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Represents a quantity of information.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Information : IQuantity<Information, double, InformationUnit>
    {
    }

    /// <summary>
    /// Represents a quantity of information.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Information<TValue> : IQuantity<Information<TValue>, TValue, InformationUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
    }
}
