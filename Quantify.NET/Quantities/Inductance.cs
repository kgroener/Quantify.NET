using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Inductance is the tendency of an electrical conductor to oppose a change in the electric current flowing through it.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Inductance : IQuantity<Inductance, double, InductanceUnit>,
        IMultiplyOperators<Inductance, ElectricCurrent, MagneticFlux>
    {

        /// <summary>
        /// Multiplies an inductance by an electric current resulting in magnetic flux linkage (Phi = L*I).
        /// </summary>
        public static MagneticFlux operator *(Inductance left, ElectricCurrent right)
        {
            return MagneticFlux.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, MagneticFluxUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies an electric current by an inductance resulting in magnetic flux linkage (Phi = I*L).
        /// </summary>
        public static MagneticFlux operator *(ElectricCurrent left, Inductance right)
        {
            return MagneticFlux.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, MagneticFluxUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a magnetic flux by an inductance resulting in electric current (I = Phi/L).
        /// </summary>
        public static ElectricCurrent operator /(MagneticFlux left, Inductance right)
        {
            return ElectricCurrent.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ElectricCurrentUnit.BaseUnit);
        }
    }

    /// <summary>
    /// Inductance is the tendency of an electrical conductor to oppose a change in the electric current flowing through it.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Inductance<TValue> : IQuantity<Inductance<TValue>, TValue, InductanceUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {

        /// <summary>
        /// Multiplies an inductance by an electric current resulting in magnetic flux linkage (Phi = L*I).
        /// </summary>
        public static MagneticFlux<TValue> operator *(Inductance<TValue> left, ElectricCurrent<TValue> right)
        {
            return MagneticFlux<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, MagneticFluxUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies an electric current by an inductance resulting in magnetic flux linkage (Phi = I*L).
        /// </summary>
        public static MagneticFlux<TValue> operator *(ElectricCurrent<TValue> left, Inductance<TValue> right)
        {
            return MagneticFlux<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, MagneticFluxUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a magnetic flux by an inductance resulting in electric current (I = Phi/L).
        /// </summary>
        public static ElectricCurrent<TValue> operator /(MagneticFlux<TValue> left, Inductance<TValue> right)
        {
            return ElectricCurrent<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ElectricCurrentUnit.BaseUnit);
        }
    }
}
