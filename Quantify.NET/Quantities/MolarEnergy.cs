using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using System.Numerics;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Molar energy is the amount of energy per amount of substance.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct MolarEnergy : IQuantity<MolarEnergy, double, MolarEnergyUnit>
    {
    }

    /// <summary>
    /// Molar energy is the amount of energy per amount of substance.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct MolarEnergy<TValue> : IQuantity<MolarEnergy<TValue>, TValue, MolarEnergyUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
    }
}