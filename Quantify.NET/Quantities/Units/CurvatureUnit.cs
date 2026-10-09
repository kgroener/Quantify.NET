using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Curvature is a measure of how sharply a curve bends at a given point, defined as the reciprocal of the radius of the osculating circle at that point.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record class CurvatureUnit : ICompositeUnit<None, LengthUnit>
    {
        /// <summary>
        /// Starts creating a new curvature unit
        /// </summary>
        public static LengthUnit.CompositeUnitBuilder<None, CurvatureUnit> Per { get; } = LengthUnit.CompositeUnitBuilder<None, CurvatureUnit>.Create(None.SIBaseUnit);

        /// <inheritdoc />
        public static CurvatureUnit SIBaseUnit { get; } = Per.Meter;
        /// <inheritdoc />
        public static CurvatureUnit BaseUnit { get; } = Per.Meter;
        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(length: -1);

        static ICompositeUnit<None, LengthUnit> ICompositeUnit<None, LengthUnit>.CreateFrom(None unit1, LengthUnit unit2)
        {
            return CreateFrom(unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out None? unit1, [NotNullWhen(true)] out LengthUnit? unit2)
        {
            return TryGetComponents<None, LengthUnit>(out unit1, out unit2);
        }

        /// <inheritdoc />
        public bool TryGetLengthComponent([NotNullWhen(true)] out LengthUnit? length)
        {
            if (TryGetComponents(out None? _, out length))
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// Creates a new curvature unit from the specified length unit.
        /// </summary>
        /// <param name="length"></param>
        /// <returns></returns>
        public static CurvatureUnit CreateFrom(LengthUnit length)
        {
            var abbreviation = $"{length.Abbreviation}⁻¹";
            return GetOrAdd(abbreviation, abr => new CurvatureUnit(abr, $"per {length.Name}", 1 / length.FactorToBase, false));
        }
    }
}
