using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // D = eps*E; eps0 = 8.8541878128e-12 F/m (CODATA 2018).
    public class PermittivityOperatorTests
    {
        [Test]
        public void Permittivity_MultipliedByFieldStrength_IsDisplacementField()
        {
            var left = new Permittivity(8.8541878128e-12, PermittivityUnit.BaseUnit);
            var right = new ElectricFieldStrength(1e6, ElectricFieldStrengthUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 8.8541878128e-6, ElectricDisplacementFieldUnit.BaseUnit.ToString());
        }

        [Test]
        public void FieldStrength_MultipliedByPermittivity_IsDisplacementField()
        {
            var left = new ElectricFieldStrength(1e6, ElectricFieldStrengthUnit.BaseUnit);
            var right = new Permittivity(8.8541878128e-12, PermittivityUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 8.8541878128e-6, ElectricDisplacementFieldUnit.BaseUnit.ToString());
        }

        [Test]
        public void DisplacementField_DividedByPermittivity_IsFieldStrength()
        {
            var left = new ElectricDisplacementField(8.8541878128e-6, ElectricDisplacementFieldUnit.BaseUnit);
            var right = new Permittivity(8.8541878128e-12, PermittivityUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 1e6, ElectricFieldStrengthUnit.BaseUnit.ToString());
        }
    }
}
