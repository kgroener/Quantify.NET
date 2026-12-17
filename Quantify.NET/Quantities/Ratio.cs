using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using System.Numerics;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Represents a ratio, which is a dimensionless quantity that expresses the relative size of two quantities.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Ratio : IQuantity<Ratio, double, RatioUnit>
    {

    }

    /// <summary>
    /// Represents a ratio, which is a dimensionless quantity that expresses the relative size of two quantities.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Ratio<T> : IQuantity<Ratio<T>, T, RatioUnit>
        where T : struct, IFloatingPoint<T>, IPowerFunctions<T> 
    {

    }
}
