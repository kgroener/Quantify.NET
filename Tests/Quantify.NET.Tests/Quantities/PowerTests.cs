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

        // Declared (prefixed) units with the same factor are preferred over the composed power-time unit, e.g. kW × h = kWh and W × s = J
        [TestCase(2, "kW", 3, "h", 6, "kWh")]
        [TestCase(2, "W", 3, "h", 6, "Wh")]
        [TestCase(2, "MW", 3, "h", 6, "MWh")]
        [TestCase(2, "mW", 3, "h", 6, "mWh")]
        [TestCase(5, "W", 2, "s", 10, "J")]
        [TestCase(3, "kW", 2, "s", 6, "kJ")]
        [TestCase(4, "W", 2, "ms", 8, "mJ")]
        [TestCase(2, "hp", 3, "h", 6, "hp·h")]
        [TestCase(2, "hpₑ", 3, "h", 6, "hpₑ·h")]
        [TestCase(1, "kW", 30, "m", 30, "kW·m")]
        [TestCase(2, "kW", 3, "d", 6, "kW·d")]
        public void Power_MultipliedByTime_KeepsPowerAndTimeUnits(double power, string powerUnit, double time, string timeUnit, double expectedValue, string expectedUnit)
        {
            var p = new Power(power, (PowerUnit)powerUnit);
            var t = new Time(time, (TimeUnit)timeUnit);
            var expected = (EnergyUnit)expectedUnit;

            var generic = Power<double>.Of(power, p.Unit) * Time<double>.Of(time, t.Unit);
            var genericCommuted = Time<double>.Of(time, t.Unit) * Power<double>.Of(power, p.Unit);

            (double Value, EnergyUnit Unit)[] results =
            [
                ((p * t).Value, (p * t).Unit),
                ((t * p).Value, (t * p).Unit),
                (generic.Value, generic.Unit),
                (genericCommuted.Value, genericCommuted.Unit),
            ];

            Assert.Multiple(() =>
            {
                foreach (var (value, unit) in results)
                {
                    Assert.That(value, Is.EqualTo(expectedValue).Within(1).Ulps);
                    Assert.That(unit, Is.SameAs(expected));
                }
            });
        }

        [Test]
        public void Power_MultipliedByTime_ComposedOfPowerAndTime_HasCorrectEnergy()
        {
            var energy = new Power(2, PowerUnit.Horsepower) * new Time(3, TimeUnit.Hour);

            Assert.That(energy.Unit, Is.EqualTo(EnergyUnit.CreateFrom(PowerUnit.Horsepower, TimeUnit.Hour)));
            Assert.That(energy.Unit.TryGetComponents(out PowerUnit? powerUnit, out TimeUnit? timeUnit), Is.True);
            Assert.That(powerUnit, Is.EqualTo(PowerUnit.Horsepower));
            Assert.That(timeUnit, Is.EqualTo(TimeUnit.Hour));
            Assert.That(energy.ConvertTo(EnergyUnit.Joule).Value, Is.EqualTo(6 * 2684519.5392).Within(1).Ulps);
        }

        [Test]
        public void Power_ComposedOfEnergyPerTime_MultipliedByTime_ReturnsEnergyUnit()
        {
            var power = new Power(4, PowerUnit.Parse("kJ/h"));

            var energy = power * new Time(30, TimeUnit.Minute);
            var commuted = new Time(30, TimeUnit.Minute) * power;

            Assert.That(energy.Unit, Is.EqualTo(EnergyUnit.Kilo.Joule));
            Assert.That(energy.Value, Is.EqualTo(2).Within(1).Ulps);
            Assert.That(commuted.Unit, Is.EqualTo(EnergyUnit.Kilo.Joule));
            Assert.That(commuted.Value, Is.EqualTo(2).Within(1).Ulps);
        }

        [Test]
        public void Power_NonLinear_MultipliedByTime_ReturnsJoule()
        {
            // 30 dBm = 1 W
            var power = new Power(30, PowerUnit.DecibelMilliwatt);
            var time = new Time(1, TimeUnit.Hour);

            var energy = power * time;
            var commuted = time * power;

            Assert.That(energy.Unit, Is.EqualTo(EnergyUnit.Joule));
            Assert.That(energy.Value, Is.EqualTo(3600).Within(1e-9).Percent);
            Assert.That(commuted.Unit, Is.EqualTo(EnergyUnit.Joule));
            Assert.That(commuted.Value, Is.EqualTo(3600).Within(1e-9).Percent);
        }

        [Test]
        public void Power_MultipliedByTime_DividedByTime_ReturnsOriginalPower()
        {
            var power = new Power(2, PowerUnit.Kilo.Watt);
            var time = new Time(3, TimeUnit.Hour);

            var energy = power * time;

            Assert.That((energy / time).ConvertTo(PowerUnit.Kilo.Watt).Value, Is.EqualTo(2).Within(1).Ulps);
            Assert.That((energy / power).ConvertTo(TimeUnit.Hour).Value, Is.EqualTo(3).Within(1).Ulps);
        }
    }
}
