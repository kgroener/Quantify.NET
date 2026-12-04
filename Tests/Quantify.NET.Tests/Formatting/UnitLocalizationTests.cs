using NUnit.Framework;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Quantities.Units.Base.Contracts;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace Quantify.NET.Tests.Formatting
{
    [NonParallelizable]
    public class UnitLocalizationTests
    {
        // Frisian is used because it is unlikely to be the current culture of the machine running the tests
        private static readonly CultureInfo Frisian = new("fy");
        private static readonly CultureInfo FrisianNetherlands = new("fy-NL");

        private sealed class DictionaryLocalizer(Dictionary<string, string> names) : IUnitNameLocalizer
        {
            public string GetName(IUnit unit)
            {
                return names.TryGetValue(unit.Abbreviation, out var name)
                    ? name
                    : UnitFormatInfo.InvariantInfo.NameLocalizer.GetName(unit);
            }
        }

        private static readonly DictionaryLocalizer TestLocalizer = new(new Dictionary<string, string>
        {
            ["m"] = "meter-fy",
            ["m·s⁻²"] = "meter per sekonde kwadraat",
        });

        [TearDown]
        public void TearDown()
        {
            UnitFormatInfo.Unregister(Frisian);
            UnitFormatInfo.Unregister(FrisianNetherlands);
        }

        [Test]
        public void Name_WithoutRegistration_UsesDefaultNames()
        {
            Assert.Multiple(() =>
            {
                Assert.That(LengthUnit.Kilo.Meter.ToString("n", Frisian), Is.EqualTo("kilometer"));
                Assert.That(AccelerationUnit.Meter.Per.Second.Squared.ToString("n", CultureInfo.InvariantCulture), Is.EqualTo("meter per second squared"));
                Assert.That(UnitFormatInfo.GetInstance(Frisian).NameLocalizer, Is.SameAs(UnitFormatInfo.InvariantInfo.NameLocalizer));
            });
        }

        [Test]
        public void Name_WithRegisteredCulture_UsesLocalizer()
        {
            UnitFormatInfo.Register(Frisian, TestLocalizer);

            Assert.Multiple(() =>
            {
                Assert.That(LengthUnit.Meter.ToString("n", Frisian), Is.EqualTo("meter-fy"));
                Assert.That(LengthUnit.Kilo.Meter.ToString("n", Frisian), Is.EqualTo("kilometer"));
                Assert.That(LengthUnit.Meter.ToString("n", CultureInfo.InvariantCulture), Is.EqualTo("meter"));
            });
        }

        [Test]
        public void Name_WithSpecificCulture_FallsBackToParentCulture()
        {
            UnitFormatInfo.Register(Frisian, TestLocalizer);

            Assert.That(LengthUnit.Meter.ToString("n", FrisianNetherlands), Is.EqualTo("meter-fy"));
        }

        [Test]
        public void Name_SpecificCultureRegistration_TakesPrecedenceOverParent()
        {
            UnitFormatInfo.Register(Frisian, TestLocalizer);
            UnitFormatInfo.Register(FrisianNetherlands, new DictionaryLocalizer(new Dictionary<string, string> { ["m"] = "meter-fy-NL" }));

            Assert.Multiple(() =>
            {
                Assert.That(LengthUnit.Meter.ToString("n", FrisianNetherlands), Is.EqualTo("meter-fy-NL"));
                Assert.That(LengthUnit.Meter.ToString("n", Frisian), Is.EqualTo("meter-fy"));
            });
        }

        [Test]
        public void Name_AfterUnregister_UsesDefaultNames()
        {
            UnitFormatInfo.Register(Frisian, TestLocalizer);

            Assert.That(UnitFormatInfo.Unregister(Frisian), Is.True);
            Assert.That(UnitFormatInfo.Unregister(Frisian), Is.False);
            Assert.That(LengthUnit.Meter.ToString("n", Frisian), Is.EqualTo("meter"));
        }

        [Test]
        public void Abbreviation_IsNotLocalized()
        {
            UnitFormatInfo.Register(Frisian, TestLocalizer);

            Assert.Multiple(() =>
            {
                Assert.That(LengthUnit.Meter.ToString("u", Frisian), Is.EqualTo("m"));
                Assert.That(AccelerationUnit.Meter.Per.Second.Squared.ToString("af", Frisian), Is.EqualTo("m/s^2"));
            });
        }

        [Test]
        public void Quantity_WithRegisteredCulture_LocalizesValueAndName()
        {
            UnitFormatInfo.Register(Frisian, TestLocalizer);
            var quantity = Acceleration.Of(9.81, AccelerationUnit.Meter.Per.Second.Squared);

            Assert.Multiple(() =>
            {
                Assert.That(quantity.ToString("{V} {U:n}", Frisian), Is.EqualTo("9,81 meter per sekonde kwadraat"));
                Assert.That(quantity.ToString("|n", Frisian), Is.EqualTo("9,81 meter per sekonde kwadraat"));
                Assert.That(quantity.ToString(null, Frisian), Is.EqualTo("9,81 m·s⁻²"));
            });
        }

        [Test]
        public void UnitFormatInfo_AsProvider_UsesLocalizerAndCultureForNumbers()
        {
            var provider = new UnitFormatInfo(new CultureInfo("nl-NL"), TestLocalizer);
            var quantity = Acceleration.Of(9.81, AccelerationUnit.Meter.Per.Second.Squared);

            Span<char> buffer = stackalloc char[64];
            Assert.That(quantity.TryFormat(buffer, out var written, "F1|n", provider), Is.True);
            var formattedQuantity = buffer[..written].ToString();
            Assert.That(LengthUnit.Meter.TryFormat(buffer, out written, "n", provider), Is.True);
            var formattedUnit = buffer[..written].ToString();

            Assert.Multiple(() =>
            {
                Assert.That(quantity.ToString("|n", provider), Is.EqualTo("9,81 meter per sekonde kwadraat"));
                Assert.That(formattedQuantity, Is.EqualTo("9,8 meter per sekonde kwadraat"));
                Assert.That(formattedUnit, Is.EqualTo("meter-fy"));
                Assert.That(UnitFormatInfo.GetInstance(provider), Is.SameAs(provider));
            });
        }

        [Test]
        public void UnitFormatInfo_ReturnedByCustomProvider_IsUsed()
        {
            var provider = new CustomProvider(new UnitFormatInfo(CultureInfo.InvariantCulture, TestLocalizer));

            Assert.That(LengthUnit.Meter.ToString("n", provider), Is.EqualTo("meter-fy"));
        }

        [Test]
        public void GetInstance_KeepsRequestedCultureForNumbers()
        {
            UnitFormatInfo.Register(Frisian, TestLocalizer);

            var info = UnitFormatInfo.GetInstance(FrisianNetherlands);

            Assert.Multiple(() =>
            {
                Assert.That(info.Culture, Is.SameAs(FrisianNetherlands));
                Assert.That(info.NameLocalizer, Is.SameAs(TestLocalizer));
                Assert.That(info.GetFormat(typeof(NumberFormatInfo)), Is.SameAs(FrisianNetherlands.NumberFormat));
                Assert.That(UnitFormatInfo.GetInstance(CultureInfo.InvariantCulture), Is.SameAs(UnitFormatInfo.InvariantInfo));
            });
        }

        [Test]
        public void Register_InvariantCulture_Throws()
        {
            Assert.Throws<ArgumentException>(() => UnitFormatInfo.Register(CultureInfo.InvariantCulture, TestLocalizer));
        }

        private sealed class CustomProvider(UnitFormatInfo unitFormatInfo) : IFormatProvider
        {
            public object? GetFormat(Type? formatType)
            {
                return formatType == typeof(UnitFormatInfo) ? unitFormatInfo : null;
            }
        }
    }
}
