using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // R = rho*L/A in 1-D form: rho/L = R, rho/R = L (unit ohm*m); copper rho ~ 1.68e-8 ohm*m (CRC Handbook).
    public class ElectricalResistivityOperatorTests
    {
        [Test]
        public void Resistivity_DividedByLength_IsResistance()
        {
            var rho = new ElectricalResistivity(1.68e-8, ElectricalResistivityUnit.BaseUnit);
            var length = new Length(1e-8, LengthUnit.BaseUnit);

            OperatorAssert.IsExpected(rho / length, 1.68, ElectricalResistanceUnit.BaseUnit.ToString());
        }

        [Test]
        public void Resistivity_DividedByResistance_IsLength()
        {
            var rho = new ElectricalResistivity(1.68e-8, ElectricalResistivityUnit.BaseUnit);
            var resistance = new ElectricalResistance(1.68, ElectricalResistanceUnit.BaseUnit);

            OperatorAssert.IsExpected(rho / resistance, 1e-8, LengthUnit.BaseUnit.ToString());
        }
    }
}
