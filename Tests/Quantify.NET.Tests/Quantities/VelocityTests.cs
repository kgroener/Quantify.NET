using Quantify.NET.Quantities;
using NUnit.Framework;
using System;
using Quantify.NET.Quantities.Units;
using Length = Quantify.NET.Quantities.Length;

namespace Quantify.NET.Tests.Types
{
    public class VelocityTests
    {
        //[TestCase(1, "m", 1, "s", 1, "m.s^-1")]
        //[TestCase(1, "m", 0.5, "mo", 2, "m.mo^-1")]
        //[TestCase(5, "ft", 2, "h", 2.5, "ft.h^-1")]
        //public void CreateVelocityByLengthAndTime(double length, string lengthUnit, double time, string timeUnit, double velocity, string velocityUnit)
        //{
        //    var l = new Length(length, (LengthUnit)lengthUnit);
        //    var t = new Time(time, (TimeUnit)timeUnit);

        //    var v = l / t;

        //    Assert.That(v.Value, Is.EqualTo(velocity));
        //    Assert.AreEqual(velocityUnit, v.Unit.ToString());
        //}

        [TestCase(1, "m/s", 1, "m/s")]
        [TestCase(1, "m/s", 1, "m.s^-1")]
        [TestCase(20, "m/s", 72, "km/h")]
        [TestCase(20, "m.s^-1", 72, "km.h^-1")]
        [TestCase(1, "ft/s", 0.68181818181818188, "mph")]
        [TestCase(1, "mph", 1, "mi/h")]
        public void Velocity_Conversion_CorrectResult(double valueFrom, string unitFrom, double expectedValue, string unitTo)
        {
            var from = new Velocity(valueFrom, (VelocityUnit)unitFrom);
            var convertedTo = from.ConvertTo((VelocityUnit)unitTo);

            Assert.That(convertedTo.Value, Is.EqualTo(expectedValue).Within(1).Ulps);
            Assert.That(from == convertedTo, Is.True);
            Assert.That(convertedTo == from, Is.True);

            var convertedBack = convertedTo.ConvertTo((VelocityUnit)unitFrom);

            Assert.That(convertedBack.Value, Is.EqualTo(valueFrom).Within(1).Ulps);

            var to = new Velocity(expectedValue, (VelocityUnit)unitTo);
            var convertedFrom = to.ConvertTo((VelocityUnit)unitFrom);

            Assert.That(convertedFrom.Value, Is.EqualTo(valueFrom).Within(3).Ulps);
        }

        //[TestCase(10, "m/s", "+", 15, "km/h", 14.166666666666668, "m/s")]
        //[TestCase(15, "km/h", "+", 10, "m/s", 51, "km/h")]
        //[TestCase(1, "km/d", "-", 41.66666666666666666, "m/h", 0, "km/d")]
        ////[TestCase(1, "c", "-", 1, "ly/yr", 0, "c", 1E-3)]
        //public void Velocity_Math_CorrectResult(double valueA, string unitA, string @operator, double valueB, string unitB, double expectedResult, string expectedResultUnit,
        //    double? tolerance = 3E-16)
        //{
        //    var a = new Velocity(valueA, (VelocityUnit)unitA);
        //    var b = new Velocity(valueB, (VelocityUnit)unitB);

        //    Velocity result;
        //    switch (@operator)
        //    {
        //        case "+":
        //            result = a + b;
        //            break;

        //        case "-":
        //            result = a - b;
        //            break;

        //        default:
        //            throw new ArgumentOutOfRangeException(nameof(@operator));
        //    }

        //    Assert.That(result.Value, Is.EqualTo(expectedResult).Within(tolerance));
        //    Assert.That(result.Unit.ToString(), Is.EqualTo(expectedResultUnit));
        //}

        //[TestCase(1, "m/s", null, "1 m/s")]
        //[TestCase(1, "m.s^-1", null, "1 m.s^-1")]
        //[TestCase(1, "m/s", "L", "1 meter per second")]
        //[TestCase(1, "km/s", "S", "1 km/s")]
        //[TestCase(1, "km/s", "L", "1 kilometer per second")]
        //[TestCase(1, "m/min", "0.00:S", "1.00 m/min")]
        //[TestCase(1, "ft/s", "0.00:L", "1.00 foot per second")]
        //[TestCase(1, "m/ms", "0.00:L", "1.00 meter per millisecond")]
        //public void Velocity_ToString_CorrectFormatting(double value, string unit, string format, string expectedResult)
        //{
        //    var quantity = new Velocity(value, (VelocityUnit)unit);
        //    Assert.That( quantity.ToString(format), Is.EqualTo(expectedResult));
        //}
    }
}