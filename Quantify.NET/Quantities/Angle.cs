using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    ///   The angle is a measurement of rotation of a point about a fixed point.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Angle : IQuantity<Angle, double, AngleUnit>,
                                           IDivisionOperators<Angle, Time, AngularFrequency>
    {
        /// <inheritdoc />
        public static AngularFrequency operator /(Angle left, Time right)
        {
            return new AngularFrequency(
                left.Value / right.Value,
                AngularFrequencyUnit.CreateFrom(left.Unit, right.Unit));
        }
    }
}
