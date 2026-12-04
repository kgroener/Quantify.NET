using Quantify.NET.Quantities.Base;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using System.Numerics;

namespace Quantify.NET.Quantities
{

    /// <summary>
    /// Kinematic viscosity is defined as the ratio of dynamic viscosity to density.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct KinematicViscosity : IQuantity<KinematicViscosity, double, KinematicViscosityUnit>,
        IMultiplyOperators<KinematicViscosity, Density, DynamicViscosity>
    {
        /// <summary>
        /// Multiplies the kinematic viscosity by density to get dynamic viscosity.
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static DynamicViscosity operator *(KinematicViscosity left, Density right)
        {
            if (left.Unit.TryGetComponents(out LengthUnit? length, out TimeUnit? time))
            {
                if (right.Unit.TryGetComponents(out MassUnit? mass, out LengthUnit? _))
                {
                    right = right.ConvertTo(DensityUnit.CreateFrom(mass, length).Simplify());
                    return DynamicViscosity.Of(left.Value * right.Value, DynamicViscosityUnit.CreateFrom(mass, length, time).Simplify());
                }
            }

            var baseLeft = left.ConvertToBaseUnit();
            var baseRight = right.ConvertToBaseUnit();

            return DynamicViscosity.Of(baseLeft.Value * baseRight.Value, DynamicViscosityUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a density by a kinematic viscosity resulting in dynamic viscosity (mu = rho*nu).
        /// </summary>
        public static DynamicViscosity operator *(Density left, KinematicViscosity right)
        {
            return DynamicViscosity.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, DynamicViscosityUnit.BaseUnit);
        }
    }

    /// <summary>
    /// Kinematic viscosity is defined as the ratio of dynamic viscosity to density.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct KinematicViscosity<TValue> : IQuantity<KinematicViscosity<TValue>, TValue, KinematicViscosityUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
        /// <summary>
        /// Multiplies the kinematic viscosity by density to get dynamic viscosity.
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static DynamicViscosity<TValue> operator *(KinematicViscosity<TValue> left, Density<TValue> right)
        {
            if (left.Unit.TryGetComponents(out LengthUnit? length, out TimeUnit? time))
            {
                if (right.Unit.TryGetComponents(out MassUnit? mass, out LengthUnit? _))
                {
                    right = right.ConvertTo(DensityUnit.CreateFrom(mass, length).Simplify());
                    return DynamicViscosity<TValue>.Of(left.Value * right.Value, DynamicViscosityUnit.CreateFrom(mass, length, time).Simplify());
                }
            }

            var baseLeft = left.ConvertToBaseUnit();
            var baseRight = right.ConvertToBaseUnit();

            return DynamicViscosity<TValue>.Of(baseLeft.Value * baseRight.Value, DynamicViscosityUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a density by a kinematic viscosity resulting in dynamic viscosity (mu = rho*nu).
        /// </summary>
        public static DynamicViscosity<TValue> operator *(Density<TValue> left, KinematicViscosity<TValue> right)
        {
            return DynamicViscosity<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, DynamicViscosityUnit.BaseUnit);
        }
    }
}
