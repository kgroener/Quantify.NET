using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Half-life is the time required for a quantity to reduce to half its initial value.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct HalfLife : IQuantity<HalfLife, double, HalfLifeUnit>
    {
    }

    /// <summary>
    /// Half-life is the time required for a quantity to reduce to half its initial value.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct HalfLife<TValue> : IQuantity<HalfLife<TValue>, TValue, HalfLifeUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
    }
}
