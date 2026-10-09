using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // mass fraction w_i = m_i/m (IUPAC Green Book 3rd ed., section 2.10).
    public class MassConcentrationOperatorTests
    {
        [Test]
        public void MassFraction_MultipliedByMass_IsComponentMass()
        {
            var left = new MassConcentration(0.035, MassConcentrationUnit.BaseUnit);
            var right = new Mass(1000, MassUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 35, MassUnit.BaseUnit.ToString());
        }
    }
}
