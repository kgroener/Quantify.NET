//using Quantify.NET.Quantities;
//using NUnit.Framework;
//using Quantify.NET.Quantities.PressureOffsets;
//using Quantify.NET.Quantities.Units;

//namespace Quantify.NET.Tests.Types
//{
//    public class PressureTests
//    {
//        [TestCase(1, "Pa", 0.01, "hPa")]
//        [TestCase(1, "Pa", 0.0075006168270416972, "mmHg")]
//        [TestCase(1, "atm", 101325, "Pa")]
//        [TestCase(1, "bar", 1E5, "Pa")]
//        [TestCase(1, "inH2O", 1, "\"H2O")]
//        [TestCase(1, "inH2O", 1, "inAq")]
//        [TestCase(1, "N/m^2", 1, "N.m^-2")]
//        [TestCase(1, "N/m^2", 1, "kg.m.s^-2.m^-2")]
//        public void Pressure_Conversion_CorrectResult(double valueFrom, string unitFrom, double expectedValue, string unitTo)
//        {
//            var from = new Pressure(valueFrom, (PressureUnit) unitFrom);
//            var convertedTo = from.AsUnit((PressureUnit)unitTo);

//            Assert.That(convertedTo.Value, Is.EqualTo(expectedValue).Within(1).Ulps);

//            var convertedBack = convertedTo.AsUnit((PressureUnit)unitFrom);

//            Assert.That(convertedBack.Value, Is.EqualTo(valueFrom).Within(1).Ulps);

//            var to = new Pressure(expectedValue, (PressureUnit)unitTo);
//            var convertedFrom = to.AsUnit((PressureUnit)unitFrom);

//            Assert.That(convertedFrom.Value, Is.EqualTo(valueFrom).Within(3).Ulps);
//        }

//        [TestCase(1, "Pa (g)", 0.01, "hPa (g)")]
//        [TestCase(1, "Pa (g)", 0.0075006168270416989, "mmHg (g)")]
//        [TestCase(1, "atm (g)", 101325, "Pa (g)")]
//        [TestCase(1, "bar (g)", 1E5, "Pa (g)")]
//        [TestCase(1, "inH2O (g)", 1, "\"H2O (g)")]
//        [TestCase(1, "inH2O (g)", 1, "inAq (g)")]
//        public void PressureGauge_Conversion_CorrectResult(double valueFrom, string unitFrom, double expectedValue, string unitTo)
//        {
//            var from = new Pressure<Gauge>(valueFrom,(PressureUnit<Gauge>) unitFrom);
//            var convertedTo = from.AsUnit((PressureUnit<Gauge>)unitTo);

//            Assert.That(convertedTo.Value, Is.EqualTo(expectedValue).Within(5).Ulps);

//            var convertedBack = convertedTo.AsUnit((PressureUnit<Gauge>)unitFrom);

//            Assert.That(convertedBack.Value, Is.EqualTo(valueFrom).Within(1).Ulps);

//            var to = new Pressure<Gauge>(expectedValue,(PressureUnit<Gauge>) unitTo);
//            var convertedFrom = to.AsUnit((PressureUnit<Gauge>)unitFrom);

//            Assert.That(convertedFrom.Value, Is.EqualTo(valueFrom).Within(3).Ulps);
//        }

//        [TestCase(0, "bar (g)", 1.01325, "bar (a)")]
//        [TestCase(0, "Pa (g)", 1013.25, "hPa (a)")]
//        [TestCase(1, "Pa (g)", 760.00750061682697, "mmHg (a)")]
//        [TestCase(1, "atm (g)", 202650, "Pa (a)")]
//        [TestCase(1, "bar (g)", 201325, "Pa (a)")]
//        [TestCase(1, "inH2O (g)", 407.78246445404625, "\"H2O (a)")]
//        [TestCase(1, "inH2O (g)", 407.78246445404625, "inAq (a)")]
//        public void PressureGauge_ConversionToAbsolute_CorrectResult(double valueFrom, string unitFrom, double expectedValue, string unitTo)
//        {
//            var from = new Pressure<Gauge>(valueFrom, (PressureUnit<Gauge>)unitFrom);
//            var convertedTo = from.AsUnit((PressureUnit<Absolute>)unitTo);

//            Assert.That(convertedTo.Value, Is.EqualTo(expectedValue).Within(1).Ulps);

//            var convertedBack = convertedTo.AsUnit((PressureUnit<Gauge>)unitFrom);

//            Assert.That(convertedBack.Value, Is.EqualTo(valueFrom).Within(1E-10));

//            var to = new Pressure<Absolute>(expectedValue,(PressureUnit<Absolute>) unitTo);
//            var convertedFrom = to.AsUnit((PressureUnit<Gauge>)unitFrom);

//            Assert.That(convertedFrom.Value, Is.EqualTo(valueFrom).Within(1E-10));
//        }
//    }
//}