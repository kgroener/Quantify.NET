using Apocalibs.Units.Types;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Units.Tests.Types
{
    public class AreaTests
    {
        [TestCase(1, "m^2", 1, "m^2")]
        [TestCase(1, "m^2", 1000000, "mm^2")]
        [TestCase(1, "km^2", 1000000, "m^2")]
        [TestCase(1, "cm^2", 100, "mm^2")]
        [TestCase(1, "dam^2", 100000000, "mm^2")]
        [TestCase(1, "yd^2", 91.44 * 91.44, "cm^2")]
        [TestCase(1, "m^2", 10.76391041670972, "ft^2")]
        public void Length_Conversion_CorrectResult(double valueFrom, string unitFrom, double expectedValue, string unitTo)
        {
            var from = new Area(valueFrom, unitFrom);
            var convertedTo = from.AsUnit(unitTo);

            Assert.That(convertedTo.Value, Is.EqualTo(expectedValue).Within(1).Ulps);

            var convertedBack = convertedTo.AsUnit(unitFrom);

            Assert.That(convertedBack.Value, Is.EqualTo(valueFrom).Within(1).Ulps);
        }
    }
}