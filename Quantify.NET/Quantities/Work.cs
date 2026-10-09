using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Numerics;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

using Quantify.NET.Attributes;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Work is a measure of energy transfer that occurs when an object is moved over a distance by an external force.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Work : IQuantity<Work, double, WorkUnit>,
        IDivisionOperators<Work, Length, Force>,
        IDivisionOperators<Work, Time, Power>
    {

        /// <summary>
        /// Divides work by a time resulting in power (P = W/t).
        /// </summary>
        public static Power operator /(Work left, Time right)
        {
            return Power.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, PowerUnit.BaseUnit);
        }

        /// <summary>
        /// Divides work by a displacement resulting in force (F = W/s).
        /// </summary>
        public static Force operator /(Work left, Length right)
        {
            if (((ICompositeUnit<ForceUnit, LengthUnit>)left.Unit).TryGetComponents(out ForceUnit? resultUnit, out LengthUnit? rightUnit))
            {
                return Force.Of(left.Value / right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Force.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ForceUnit.BaseUnit);
        }
    }
}
