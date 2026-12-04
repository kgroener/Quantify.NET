using System;
using System.Collections;
using System.Numerics;
using System.Reflection;
using NUnit.Framework;
using Quantify.NET.Numerics;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // Gauge pressure is referenced to one standard atmosphere (101325 Pa, NIST SP 330); absolute pressure to a perfect vacuum.
    [TestFixture(typeof(double))]
    [TestFixture(typeof(Rational128))]
    public class PressureOffsetTests<T>
        where T : struct, IFloatingPoint<T>, IPowerFunctions<T>
    {
        private const double Tolerance = 1e-9;

        private static T V(double value) => T.CreateChecked((decimal)value);

        private static double D(T value) => double.CreateChecked(value);

        private static Pressure<T, TTo> ConvertReference<TFrom, TTo>(Pressure<T, TFrom> pressure)
            where TFrom : IPressureOffset<TFrom>
            where TTo : IPressureOffset<TTo>
            => TFrom.ConvertTo<T, TTo>(pressure);

        [Test]
        public void Unit_Gauge_HasGaugePostFixAndKeepsBaseForm()
        {
            var unit = PressureUnit.Bar.Gauge();

            Assert.Multiple(() =>
            {
                Assert.That(unit.Abbreviation, Is.EqualTo("bar (g)"));
                Assert.That(unit.BaseForm, Is.EqualTo(PressureUnit.Bar));
                Assert.That(unit.FactorToBase, Is.EqualTo(PressureUnit.Bar.FactorToBase));
            });
        }

        [Test]
        public void Unit_Absolute_HasAbsolutePostFix()
        {
            Assert.That(PressureUnit.Pascal.Absolute().Abbreviation, Is.EqualTo("Pa (a)"));
        }

        [Test]
        public void Unit_Differential_HasDifferentialPostFix()
        {
            Assert.That(PressureUnit.Pascal.Differential().Abbreviation, Is.EqualTo("Pa (d)"));
        }

        [Test]
        public void Unit_ReferencedTo_IsEquivalentToNamedExtension()
        {
            Assert.That(PressureUnit.Bar.ReferencedTo<Gauge>(), Is.EqualTo(PressureUnit.Bar.Gauge()));
        }

        [Test]
        public void Unit_BaseUnit_IsReferencedPascal()
        {
            Assert.Multiple(() =>
            {
                Assert.That(PressureUnit<Gauge>.BaseUnit.BaseForm, Is.EqualTo(PressureUnit.BaseUnit));
                Assert.That(PressureUnit<Gauge>.BaseUnit.Abbreviation, Is.EqualTo("Pa (g)"));
                Assert.That(PressureUnit<Absolute>.Dimensions, Is.EqualTo(PressureUnit.Dimensions));
            });
        }

        [Test]
        public void Unit_CreateFrom_ReturnsDifferentialUnitWithSameBaseForm()
        {
            var delta = PressureUnit<Gauge>.CreateFrom(PressureUnit.Bar.Gauge());

            Assert.Multiple(() =>
            {
                Assert.That(delta.BaseForm, Is.EqualTo(PressureUnit.Bar));
                Assert.That(delta.Abbreviation, Is.EqualTo("bar (d)"));
            });
        }

        [Test]
        public void Unit_ReferencedWrappers_AreCachedPerBaseForm()
        {
            Assert.Multiple(() =>
            {
                Assert.That(PressureUnit.Bar.Gauge(), Is.SameAs(PressureUnit.Bar.Gauge()));
                Assert.That(PressureUnit.Bar.ReferencedTo<Gauge>(), Is.SameAs(PressureUnit.Bar.Gauge()));
                Assert.That(PressureUnit.Bar.Absolute(), Is.SameAs(PressureUnit.Bar.ReferencedTo<Absolute>()));
                Assert.That(PressureUnit.Bar.Differential(), Is.SameAs(PressureUnit.Bar.ReferencedTo<Differential>()));
                Assert.That(PressureUnit<Gauge>.CreateFrom(PressureUnit.Bar.Gauge()), Is.SameAs(PressureUnit.Bar.Differential()));
                Assert.That(PressureUnit<Absolute>.CreateFrom(PressureUnit.Bar.Absolute()), Is.SameAs(PressureUnit<Gauge>.CreateFrom(PressureUnit.Bar.Gauge())));
            });
        }

        [Test]
        public void Unit_BaseUnits_AreInitializedOnce()
        {
            Assert.Multiple(() =>
            {
                Assert.That(PressureUnit<Gauge>.BaseUnit, Is.SameAs(PressureUnit<Gauge>.BaseUnit));
                Assert.That(PressureUnit<Gauge>.BaseUnit, Is.SameAs(PressureUnit.BaseUnit.Gauge()));
                Assert.That(PressureUnit<Gauge>.SIBaseUnit, Is.SameAs(PressureUnit<Gauge>.SIBaseUnit));
                Assert.That(PressureUnit<Gauge>.SIBaseUnit, Is.SameAs(PressureUnit.SIBaseUnit.Gauge()));
            });
        }

        [Test]
        public void ReferencedPressureArithmetic_ReusesUnitInstances()
        {
            var gauge = Pressure<T, Gauge>.Of(V(2), PressureUnit.Bar.Gauge());
            var delta = Pressure<T, Differential>.Of(V(50000), PressureUnit.Pascal.Differential());

            var first = gauge + delta;
            var second = gauge + delta;
            var third = gauge - delta;

            Assert.Multiple(() =>
            {
                Assert.That(second.Unit, Is.SameAs(first.Unit));
                Assert.That(third.Unit, Is.SameAs(first.Unit));
                Assert.That(first.Unit, Is.SameAs(PressureUnit.Bar.Gauge()));
            });
        }

        [Test]
        [NonParallelizable]
        public void ReferencedPressureArithmetic_DoesNotGrowConversionCache()
        {
            var gauge = Pressure<T, Gauge>.Of(V(2), PressureUnit.Bar.Gauge());
            var delta = Pressure<T, Differential>.Of(V(50000), PressureUnit.Pascal.Differential());

            _ = gauge + delta;
            _ = gauge - delta;
            _ = delta.ConvertToBaseUnit();
            var countAfterWarmUp = LinearConversionCount<PressureUnit<Differential>>();

            for (var i = 0; i < 100; i++)
            {
                _ = gauge + delta;
                _ = gauge - delta;
                _ = delta.ConvertToBaseUnit();
            }

            Assert.That(LinearConversionCount<PressureUnit<Differential>>(), Is.EqualTo(countAfterWarmUp));
        }

        private static int LinearConversionCount<TUnit>()
        {
            var field = typeof(TUnit).BaseType!.GetField("LinearConversions", BindingFlags.NonPublic | BindingFlags.Static)!;
            return ((ICollection)field.GetValue(null)!).Count;
        }

        [Test]
        public void Of_KeepsValueAndUnit()
        {
            var pressure = Pressure<T, Gauge>.Of(V(2.5), PressureUnit.Bar.Gauge());

            Assert.Multiple(() =>
            {
                Assert.That(D(pressure.Value), Is.EqualTo(2.5).Within(Tolerance));
                Assert.That(pressure.Unit, Is.EqualTo(PressureUnit.Bar.Gauge()));
            });
        }

        [TestCase(1, 100000)]
        [TestCase(-0.5, -50000)]
        public void ConvertTo_SameReference_ScalesWithoutOffset(double bar, double expectedPascal)
        {
            var pressure = Pressure<T, Gauge>.Of(V(bar), PressureUnit.Bar.Gauge());

            var converted = pressure.ConvertTo(PressureUnit.Pascal.Gauge());

            Assert.Multiple(() =>
            {
                Assert.That(D(converted.Value), Is.EqualTo(expectedPascal).Within(Tolerance));
                Assert.That(converted.Unit, Is.EqualTo(PressureUnit.Pascal.Gauge()));
            });
        }

        [Test]
        public void ConvertToBaseUnit_ConvertsToReferencedPascal()
        {
            var pressure = Pressure<T, Absolute>.Of(V(1), PressureUnit.Atmosphere.Absolute());

            var converted = pressure.ConvertToBaseUnit();

            Assert.Multiple(() =>
            {
                Assert.That(D(converted.Value), Is.EqualTo(101325).Within(Tolerance));
                Assert.That(converted.Unit, Is.EqualTo(PressureUnit.Pascal.Absolute()));
            });
        }

        [TestCase(1)]
        [TestCase(0)]
        [TestCase(-1.01325)]
        public void ExplicitCast_Gauge_KeepsValue(double gaugeBar)
        {
            var gauge = Pressure<T, Gauge>.Of(V(gaugeBar), PressureUnit.Bar.Gauge());

            var pressure = (Pressure<T>)gauge;

            Assert.That(D(pressure.ConvertTo(PressureUnit.Bar).Value), Is.EqualTo(gaugeBar).Within(Tolerance));
        }

        [Test]
        public void ExplicitCast_Absolute_KeepsValue()
        {
            var absolute = Pressure<T, Absolute>.Of(V(3), PressureUnit.Bar.Absolute());

            var pressure = (Pressure<T>)absolute;

            Assert.That(D(pressure.ConvertTo(PressureUnit.Bar).Value), Is.EqualTo(3).Within(Tolerance));
        }

        [Test]
        public void Add_DifferentialInSameUnit_AddsValue()
        {
            var gauge = Pressure<T, Gauge>.Of(V(2), PressureUnit.Bar.Gauge());
            var delta = Pressure<T, Differential>.Of(V(0.5), PressureUnit.Bar.Differential());

            var result = gauge + delta;

            Assert.Multiple(() =>
            {
                Assert.That(D(result.Value), Is.EqualTo(2.5).Within(Tolerance));
                Assert.That(result.Unit, Is.EqualTo(PressureUnit.Bar.Gauge()));
            });
        }

        [Test]
        public void Add_DifferentialInOtherUnit_ConvertsDeltaToLeftUnit()
        {
            var gauge = Pressure<T, Gauge>.Of(V(2), PressureUnit.Bar.Gauge());
            var delta = Pressure<T, Differential>.Of(V(50000), PressureUnit.Pascal.Differential());

            var result = gauge + delta;

            Assert.Multiple(() =>
            {
                Assert.That(D(result.Value), Is.EqualTo(2.5).Within(Tolerance));
                Assert.That(result.Unit, Is.EqualTo(PressureUnit.Bar.Gauge()));
            });
        }

        [Test]
        public void Subtract_DifferentialInOtherUnit_ConvertsDeltaToLeftUnit()
        {
            var absolute = Pressure<T, Absolute>.Of(V(200000), PressureUnit.Pascal.Absolute());
            var delta = Pressure<T, Differential>.Of(V(1), PressureUnit.Bar.Differential());

            var result = absolute - delta;

            Assert.Multiple(() =>
            {
                Assert.That(D(result.Value), Is.EqualTo(100000).Within(Tolerance));
                Assert.That(result.Unit, Is.EqualTo(PressureUnit.Pascal.Absolute()));
            });
        }

        [Test]
        public void Add_DifferentialToDifferential_AddsValue()
        {
            var left = Pressure<T, Differential>.Of(V(1), PressureUnit.Bar.Differential());
            var right = Pressure<T, Differential>.Of(V(25000), PressureUnit.Pascal.Differential());

            var result = left + right;

            Assert.That(D(result.Value), Is.EqualTo(1.25).Within(Tolerance));
        }

        [Test]
        public void MultiplyAndDivide_ByScalar_KeepUnit()
        {
            var gauge = Pressure<T, Gauge>.Of(V(2), PressureUnit.Bar.Gauge());

            var multiplied = gauge * V(3);
            var divided = gauge / V(4);

            Assert.Multiple(() =>
            {
                Assert.That(D(multiplied.Value), Is.EqualTo(6).Within(Tolerance));
                Assert.That(D(divided.Value), Is.EqualTo(0.5).Within(Tolerance));
                Assert.That(multiplied.Unit, Is.EqualTo(PressureUnit.Bar.Gauge()));
                Assert.That(divided.Unit, Is.EqualTo(PressureUnit.Bar.Gauge()));
            });
        }

        [Test]
        public void Compare_SameReferenceDifferentUnits_ComparesPhysicalValue()
        {
            var oneBar = Pressure<T, Gauge>.Of(V(1), PressureUnit.Bar.Gauge());
            var fiftyKiloPascal = Pressure<T, Gauge>.Of(V(50000), PressureUnit.Pascal.Gauge());
            var hundredKiloPascal = Pressure<T, Gauge>.Of(V(100000), PressureUnit.Pascal.Gauge());

            Assert.Multiple(() =>
            {
                Assert.That(oneBar > fiftyKiloPascal, Is.True);
                Assert.That(fiftyKiloPascal < oneBar, Is.True);
                Assert.That(oneBar.CompareTo(hundredKiloPascal), Is.Zero);
                Assert.That(oneBar.IsSameAs(hundredKiloPascal), Is.True);
            });
        }

        [Test]
        public void Cast_ToOtherValueType_KeepsValueAndReference()
        {
            var gauge = Pressure<T, Gauge>.Of(V(1.5), PressureUnit.Bar.Gauge());

            Pressure<double, Gauge> cast = gauge.Cast<double>();

            Assert.Multiple(() =>
            {
                Assert.That(cast.Value, Is.EqualTo(1.5).Within(Tolerance));
                Assert.That(cast.Unit, Is.EqualTo(PressureUnit.Bar.Gauge()));
            });
        }

        [TestCase(1, 2.01325)]
        [TestCase(0, 1.01325)]
        [TestCase(-1.01325, 0)]
        public void ConvertReference_GaugeToAbsolute_AddsAtmosphericPressure(double gaugeBar, double expectedAbsoluteBar)
        {
            var gauge = Pressure<T, Gauge>.Of(V(gaugeBar), PressureUnit.Bar.Gauge());

            var absolute = ConvertReference<Gauge, Absolute>(gauge);

            Assert.That(D(absolute.ConvertTo(PressureUnit.Bar.Absolute()).Value), Is.EqualTo(expectedAbsoluteBar).Within(Tolerance));
        }

        [TestCase(2.01325, 1)]
        [TestCase(1.01325, 0)]
        [TestCase(0, -1.01325)]
        public void ConvertReference_AbsoluteToGauge_SubtractsAtmosphericPressure(double absoluteBar, double expectedGaugeBar)
        {
            var absolute = Pressure<T, Absolute>.Of(V(absoluteBar), PressureUnit.Bar.Absolute());

            var gauge = ConvertReference<Absolute, Gauge>(absolute);

            Assert.That(D(gauge.ConvertTo(PressureUnit.Bar.Gauge()).Value), Is.EqualTo(expectedGaugeBar).Within(Tolerance));
        }

        [Test]
        public void ConvertReference_GaugeToAbsoluteAndBack_RoundTrips()
        {
            var gauge = Pressure<T, Gauge>.Of(V(3.5), PressureUnit.Bar.Gauge());

            var roundTripped = ConvertReference<Absolute, Gauge>(ConvertReference<Gauge, Absolute>(gauge));

            Assert.That(D(roundTripped.ConvertTo(PressureUnit.Bar.Gauge()).Value), Is.EqualTo(3.5).Within(Tolerance));
        }

        [Test]
        public void ConvertReference_SameReference_KeepsValueAndUnit()
        {
            var gauge = Pressure<T, Gauge>.Of(V(2), PressureUnit.Bar.Gauge());

            var converted = ConvertReference<Gauge, Gauge>(gauge);

            Assert.Multiple(() =>
            {
                Assert.That(D(converted.Value), Is.EqualTo(2).Within(Tolerance));
                Assert.That(converted.Unit, Is.EqualTo(PressureUnit.Bar.Gauge()));
            });
        }

        [Test]
        public void ConvertReference_DifferentialToDifferential_KeepsValueAndUnit()
        {
            var delta = Pressure<T, Differential>.Of(V(2), PressureUnit.Bar.Differential());

            var converted = ConvertReference<Differential, Differential>(delta);

            Assert.Multiple(() =>
            {
                Assert.That(D(converted.Value), Is.EqualTo(2).Within(Tolerance));
                Assert.That(converted.Unit, Is.EqualTo(PressureUnit.Bar.Differential()));
            });
        }

        [Test]
        public void ConvertReference_DifferentialToGauge_Throws()
        {
            var delta = Pressure<T, Differential>.Of(V(2), PressureUnit.Bar.Differential());

            Assert.Throws<InvalidOperationException>(() => ConvertReference<Differential, Gauge>(delta));
        }

        [Test]
        public void ConvertReference_DifferentialToAbsolute_Throws()
        {
            var delta = Pressure<T, Differential>.Of(V(2), PressureUnit.Bar.Differential());

            Assert.Throws<InvalidOperationException>(() => ConvertReference<Differential, Absolute>(delta));
        }

        [Test]
        public void ConvertReference_GaugeToDifferential_Throws()
        {
            var gauge = Pressure<T, Gauge>.Of(V(2), PressureUnit.Bar.Gauge());

            Assert.Throws<InvalidOperationException>(() => ConvertReference<Gauge, Differential>(gauge));
        }
    }
}
