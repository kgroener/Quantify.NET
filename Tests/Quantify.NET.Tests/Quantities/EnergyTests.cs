using NUnit.Framework;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Quantities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Quantify.NET.Extensions;

namespace Quantify.NET.Tests.Quantities
{
    class EnergyTests
    {
        [Test]
        public void Energy_IsNotSI_False()
        {
            Assert.That(EnergyUnit.Dimensions.IsSI(), Is.False);
        }

        [TestCase(1, "N.m", 0.001, "kN.m")]
        [TestCase(1, "J", 1, "N.m")]
        [TestCase(1, "kg.m^2/s^2", 1, "J")]
        [TestCase(1, "kg.m^2.s^-2", 1E7, "erg")]
        [TestCase(1E19, "eV", 1.602176634, "J")]
        [TestCase(1, "J", 0.23900573613766729, "cal")]
        [TestCase(1, "BTU", 1, "Btu")]
        [TestCase(1, "kBtu", 1.0550558499999998, "MJ")]
        public void Energy_Conversion_CorrectResult(double valueFrom, string unitFrom, double expectedValue, string unitTo)
        {
            var from = new Energy(valueFrom, (EnergyUnit)unitFrom);
            var convertedTo = from.ConvertTo((EnergyUnit)unitTo);

            Assert.That(convertedTo.Value, Is.EqualTo(expectedValue).Within(1).Ulps);
            Assert.That(from == convertedTo, Is.True);
            Assert.That(convertedTo == from, Is.True);

            var convertedBack = convertedTo.ConvertTo((EnergyUnit)unitFrom);

            Assert.That(convertedBack.Value, Is.EqualTo(valueFrom).Within(1).Ulps);

            var to = new Energy(expectedValue, (EnergyUnit)unitTo);
            var convertedFrom = to.ConvertTo((EnergyUnit)unitFrom);

            Assert.That(convertedFrom.Value, Is.EqualTo(valueFrom).Within(3).Ulps);
        }
    }
}
