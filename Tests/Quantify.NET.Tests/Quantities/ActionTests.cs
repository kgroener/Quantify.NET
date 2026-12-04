using NUnit.Framework;
using Quantify.NET.Quantities.Units;
using Action = Quantify.NET.Quantities.Action;

namespace Quantify.NET.Tests.Quantities
{
    public class ActionTests
    {
        // J·s / s = J (BIPM SI Brochure 9th ed., Table 5).
        [TestCase(10, "J.s", 2, "s", 5, "J")]
        [TestCase(1, "kJ.h", 30, "min", 2, "kJ")]
        public void Action_DividedByTime_IsEnergy(double a, string unitA, double b, string unitB, double expected, string expectedUnit)
        {
            var result = new Action(a, (ActionUnit)unitA) / new Quantify.NET.Quantities.Time(b, (TimeUnit)unitB);
            OperatorAssert.IsExpected(result, expected, expectedUnit);
        }

        [TestCase(10, "J.s", 2, "J", 5, "s")]
        [TestCase(1, "kJ.h", 500, "J", 2, "h")]
        public void Action_DividedByEnergy_IsTime(double a, string unitA, double b, string unitB, double expected, string expectedUnit)
        {
            var result = new Action(a, (ActionUnit)unitA) / new Quantify.NET.Quantities.Energy(b, (EnergyUnit)unitB);
            OperatorAssert.IsExpected(result, expected, expectedUnit);
        }

        // E = h·f, Planck constant h = 6.62607015e-34 J·s exact (CODATA 2018 / SI 2019); 1 Hz photon = 6.62607015e-34 J.
        [TestCase(6.62607015e-34, "J.s", 1, "Hz", 6.62607015e-34, "J")]
        [TestCase(6.62607015e-34, "J.s", 5e14, "Hz", 3.313035075e-19, "J")]
        public void Action_MultipliedByFrequency_IsEnergy(double a, string unitA, double b, string unitB, double expected, string expectedUnit)
        {
            var action = new Action(a, (ActionUnit)unitA);
            var frequency = new Quantify.NET.Quantities.Frequency(b, (FrequencyUnit)unitB);

            OperatorAssert.IsExpected(action * frequency, expected, expectedUnit);
            OperatorAssert.IsExpected(frequency * action, expected, expectedUnit);
        }

        [Test]
        public void ActionUnit_CreateFromThreeComponents_ReusesComponentCachedUnit()
        {
            var first = ActionUnit.CreateFrom(MassUnit.Kilo.Gram, LengthUnit.Meter, TimeUnit.Second);
            var second = ActionUnit.CreateFrom(MassUnit.Kilo.Gram, LengthUnit.Meter, TimeUnit.Second);

            Assert.That(second, Is.SameAs(first));
        }
    }
}
