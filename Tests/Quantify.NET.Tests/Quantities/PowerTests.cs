using NUnit.Framework;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Quantities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quantify.NET.Tests.Quantities
{
    public class PowerTests
    {
        [TestCase(1, "W", 1, "W")]
        [TestCase(1000, "W", 1, "kW")]
        [TestCase(1, "kW", 1000, "W")]
        [TestCase(1, "MW", 1000000, "W")]
        [TestCase(1, "W", 0.001, "kW")]
        [TestCase(1, "hp", 745.699872, "kg.m².s⁻³")]
        [TestCase(0, "dBm", 0.001, "W")]
        [TestCase(0, "dBm", 1, "mW")]
        [TestCase(1, "dBm", 1.2589254117941673, "mW")]
        [TestCase(2, "dBm", 1.5848931924611136, "mW")]
        [TestCase(3, "dBm", 1.9952623149688793, "mW")]
        [TestCase(20, "dBm", 100, "mW")]
        [TestCase(-20, "dBm", 10, "µW")]
        [TestCase(420, "dBm", 1E39, "W")]
        [TestCase(double.NegativeInfinity, "dBm", 0, "W")]
        public void Power_Conversion_CorrectResult(double valueFrom, string unitFrom, double expectedValue, string unitTo)
        {
            var from = new Power(valueFrom, (PowerUnit)unitFrom);
            var convertedTo = from.ConvertTo((PowerUnit)unitTo);

            Assert.That(convertedTo.Value, Is.EqualTo(expectedValue).Within(1).Ulps);

            Assert.That(from == convertedTo, Is.True);
            Assert.That(convertedTo == from, Is.True);

            var convertedBack = convertedTo.ConvertTo((PowerUnit)unitFrom);

            // A ULP tolerance is meaningless around zero, the exact logarithm of a non-exact double (e.g. 0.001) is not exactly zero
            if (valueFrom == 0)
            {
                Assert.That(convertedBack.Value, Is.EqualTo(valueFrom).Within(1E-15));
            }
            else
            {
                Assert.That(convertedBack.Value, Is.EqualTo(valueFrom).Within(1).Ulps);
            }

            var to = new Power(expectedValue, (PowerUnit)unitTo);
            var convertedFrom = to.ConvertTo((PowerUnit)unitFrom);

            if (valueFrom == 0)
            {
                Assert.That(convertedFrom.Value, Is.EqualTo(valueFrom).Within(1E-15));
            }
            else
            {
                Assert.That(convertedFrom.Value, Is.EqualTo(valueFrom).Within(3).Ulps);
            }
        }
    }
}
