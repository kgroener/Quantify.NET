using System;
using System.Collections.Generic;
using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Accuracy
{

	internal class UnitConversionAccuracyTests
	{
		private const long MAX_ULPS = 1;

		private static readonly double[] Values =
		[
			1,
			0.1,
			1d / 3,
			2.5,
			123.456789,
			9.80665,
			Math.PI,
			-273.15,
			1E-10,
			6.02214076E23,
		];

		[Test]
		public void MassUnit_Convert_AccuracyWithinSpecification()
		{
			var m1 = Mass.Of(1, MassUnit.Kilo.Gram);

			AccuracyAssertHelper.AssertWithinUlps(m1, MassUnit.Pound, 2.2046226218487757, 0);
		}

		// (quantity, from, to, exact ratio numerator, exact ratio denominator) where value[to] = value[from] * num / den
		private static readonly (string Quantity, string From, string To, long Num, long Den)[] PrefixedSIConversions =
		[
			("Length", "km", "m", 1000, 1),
			("Length", "m", "mm", 1000, 1),
			("Length", "cm", "mm", 10, 1),
			("Length", "km", "nm", 1000000000000, 1),
			("Length", "mm", "km", 1, 1000000),
			("Mass", "kg", "g", 1000, 1),
			("Mass", "g", "kg", 1, 1000),
			("Mass", "mg", "kg", 1, 1000000),
			("Mass", "t", "g", 1000000, 1),
			("Time", "ms", "s", 1, 1000),
			("Time", "min", "s", 60, 1),
			("Time", "h", "s", 3600, 1),
			("Time", "d", "min", 1440, 1),
			("Time", "ms", "h", 1, 3600000),
		];

		private static readonly (string Quantity, string From, string To, long Num, long Den)[] ImperialConversions =
		[
			("Mass", "lb", "kg", 45359237, 100000000),
			("Mass", "oz", "g", 226796185, 8000000),
			("Mass", "lb", "oz", 16, 1),
			("Length", "ft", "m", 381, 1250),
			("Length", "in", "cm", 127, 50),
			("Length", "yd", "ft", 3, 1),
			("Length", "mi", "km", 201168, 125000),
			("Length", "mi", "ft", 5280, 1),
			("Length", "nmi", "mi", 1852 * 125, 201168),
		];

		private static readonly (string Quantity, string From, string To, long Num, long Den)[] CompoundConversions =
		[
			("Velocity", "km/h", "m/s", 5, 18),
			("Velocity", "mi/h", "km/h", 201168, 125000),
			("Velocity", "ft/s", "m/s", 381, 1250),
			("Velocity", "ft/min", "km/h", 381 * 60, 1250 * 1000),
			("Acceleration", "km/h^2", "m/s^2", 1, 12960),
			("Acceleration", "cm/min^2", "km/h^2", 36, 1000),
			("Acceleration", "ft/s^2", "m/s^2", 381, 1250),
			("Acceleration", "m.s^-2", "km.h^-2", 12960, 1),
			("AbsorbedDose", "Gy", "rad", 100, 1),
			("AbsorbedDose", "rad", "mGy", 10, 1),
			("Energy", "kJ", "J", 1000, 1),
			("Energy", "Btu", "J", 21101117, 20000),
			("Energy", "cal", "kJ", 523, 125000),
			("Energy", "ft.lbf", "J", 3389544870828501, 2500000000000000),
			("Energy", "Btu", "cal", 21101117 * 125L, 20000 * 523L),
		];

		// value[to] = value[from] * scaleNum / scaleDen + offsetNum / offsetDen
		private static readonly (string From, string To, long ScaleNum, long ScaleDen, long OffsetNum, long OffsetDen)[] TemperatureConversions =
		[
			("°C", "K", 1, 1, 27315, 100),
			("K", "°C", 1, 1, -27315, 100),
			("°F", "K", 5, 9, 45967, 180),
			("K", "°F", 9, 5, -45967, 100),
			("°R", "K", 5, 9, 0, 1),
			("K", "°R", 9, 5, 0, 1),
			("°Ré", "K", 5, 4, 27315, 100),
			("°F", "°C", 5, 9, -160, 9),
			("°C", "°F", 9, 5, 32, 1),
		];

		private static IEnumerable<TestCaseData> ToCases((string Quantity, string From, string To, long Num, long Den)[] conversions)
		{
			foreach (var (quantity, from, to, num, den) in conversions)
			{
				foreach (var value in Values)
				{
					yield return new TestCaseData(quantity, value, from, to, num, den);
					yield return new TestCaseData(quantity, value, to, from, den, num);
				}
			}
		}

		private static IEnumerable<TestCaseData> PrefixedSICases() => ToCases(PrefixedSIConversions);

		private static IEnumerable<TestCaseData> ImperialCases() => ToCases(ImperialConversions);

		private static IEnumerable<TestCaseData> CompoundCases() => ToCases(CompoundConversions);

		private static IEnumerable<TestCaseData> TemperatureCases()
		{
			foreach (var c in TemperatureConversions)
			{
				foreach (var value in Values)
				{
					yield return new TestCaseData(value, c.From, c.To, c.ScaleNum, c.ScaleDen, c.OffsetNum, c.OffsetDen);
				}
			}
		}

		[TestCaseSource(nameof(PrefixedSICases))]
		public void PrefixedSIUnit_Convert_CorrectlyRounded(string quantity, double value, string from, string to, long num, long den)
			=> AssertCorrectlyRounded(quantity, value, from, to, num, den);

		[TestCaseSource(nameof(PrefixedSICases))]
		public void PrefixedSIUnit_Convert_RoundTripsExactly(string quantity, double value, string from, string to, long num, long den)
			=> AssertRoundTrip(quantity, value, from, to, num, den);

		[TestCaseSource(nameof(ImperialCases))]
		public void ImperialUnit_Convert_CorrectlyRounded(string quantity, double value, string from, string to, long num, long den)
			=> AssertCorrectlyRounded(quantity, value, from, to, num, den);

		[TestCaseSource(nameof(ImperialCases))]
		public void ImperialUnit_Convert_RoundTripsExactly(string quantity, double value, string from, string to, long num, long den)
			=> AssertRoundTrip(quantity, value, from, to, num, den);

		[TestCaseSource(nameof(CompoundCases))]
		public void CompoundUnit_Convert_CorrectlyRounded(string quantity, double value, string from, string to, long num, long den)
			=> AssertCorrectlyRounded(quantity, value, from, to, num, den);

		[TestCaseSource(nameof(CompoundCases))]
		public void CompoundUnit_Convert_RoundTripsExactly(string quantity, double value, string from, string to, long num, long den)
			=> AssertRoundTrip(quantity, value, from, to, num, den);

		[TestCaseSource(nameof(TemperatureCases))]
		public void TemperatureUnit_Convert_CorrectlyRounded(double value, string from, string to, long scaleNum, long scaleDen, long offsetNum, long offsetDen)
		{
			var expected = ExactArithmetic.Affine(value, scaleNum, scaleDen, offsetNum, offsetDen);
			var actual = Temperature.Of(value, (TemperatureUnit)from).ConvertTo((TemperatureUnit)to).Value;
			var distance = AccuracyAssertHelper.GetUlpDistance(actual, expected);
			Assert.That(distance, Is.LessThanOrEqualTo(MAX_ULPS), $"Converting {value:R} {from} to {to}: expected {expected:R}, got {actual:R} ({distance} ULPs off)");
		}

		[TestCaseSource(nameof(TemperatureCases))]
		public void TemperatureUnit_Convert_RoundTripsExactly(double value, string from, string to, long scaleNum, long scaleDen, long offsetNum, long offsetDen)
		{
			var forward = ExactArithmetic.Affine(value, scaleNum, scaleDen, offsetNum, offsetDen);
			var bestRoundTrip = ExactArithmetic.Affine(forward, scaleDen, scaleNum, -offsetNum * scaleDen, offsetDen * scaleNum);
			Assume.That(bestRoundTrip, Is.EqualTo(value), "An exact round-trip is not achievable with correctly rounded conversions for this value.");

			var roundTripped = Temperature.Of(value, (TemperatureUnit)from).ConvertTo((TemperatureUnit)to).ConvertTo((TemperatureUnit)from).Value;
			Assert.That(roundTripped, Is.EqualTo(value), $"Round-trip {from} -> {to} -> {from} changed value {value:R} to {roundTripped:R}");
		}

		[TestCaseSource(nameof(GenericValueCases))]
		public void FloatMass_Convert_RoundTripsExactly(double value, string from, string to)
		{
			var input = (float)value;
			var bestForward = (float)Mass.Of((double)input, (MassUnit)from).ConvertTo((MassUnit)to).Value;
			var bestRoundTrip = (float)Mass.Of((double)bestForward, (MassUnit)to).ConvertTo((MassUnit)from).Value;
			Assume.That(bestRoundTrip, Is.EqualTo(input), "An exact round-trip is not achievable with correctly rounded conversions for this value.");

			AccuracyAssertHelper.AssertRoundTrip<Mass<float>, float, MassUnit>(Mass<float>.Of((float)value, (MassUnit)from), (MassUnit)to);
		}

		[TestCaseSource(nameof(GenericValueCases))]
		public void FloatMass_Convert_WithinSinglePrecision(double value, string from, string to)
		{
			var expected = Mass.Of((double)(float)value, (MassUnit)from).ConvertTo((MassUnit)to).Value;
			var actual = Mass<float>.Of((float)value, (MassUnit)from).ConvertTo((MassUnit)to).Value;

			Assert.That(actual, Is.EqualTo((float)expected).Within(1).Ulps);
		}

		private static IEnumerable<TestCaseData> GenericValueCases()
		{
			(string From, string To)[] pairs = [("kg", "lb"), ("g", "oz"), ("kg", "g"), ("mg", "t")];

			foreach (var (from, to) in pairs)
			{
				foreach (var value in Values)
				{
					yield return new TestCaseData(value, from, to);
					yield return new TestCaseData(value, to, from);
				}
			}
		}

		private static void AssertCorrectlyRounded(string quantity, double value, string from, string to, long num, long den)
		{
			var expected = ExactArithmetic.Affine(value, num, den);

			switch (quantity)
			{
				case "Length":
					AccuracyAssertHelper.AssertWithinUlps(Length.Of(value, (LengthUnit)from), (LengthUnit)to, expected, MAX_ULPS);
					break;
				case "Mass":
					AccuracyAssertHelper.AssertWithinUlps(Mass.Of(value, (MassUnit)from), (MassUnit)to, expected, MAX_ULPS);
					break;
				case "Time":
					AccuracyAssertHelper.AssertWithinUlps(Time.Of(value, (TimeUnit)from), (TimeUnit)to, expected, MAX_ULPS);
					break;
				case "Velocity":
					AccuracyAssertHelper.AssertWithinUlps(Velocity.Of(value, (VelocityUnit)from), (VelocityUnit)to, expected, MAX_ULPS);
					break;
				case "Acceleration":
					AccuracyAssertHelper.AssertWithinUlps(Acceleration.Of(value, (AccelerationUnit)from), (AccelerationUnit)to, expected, MAX_ULPS);
					break;
				case "AbsorbedDose":
					AccuracyAssertHelper.AssertWithinUlps(AbsorbedDose.Of(value, (AbsorbedDoseUnit)from), (AbsorbedDoseUnit)to, expected, MAX_ULPS);
					break;
				case "Energy":
					AccuracyAssertHelper.AssertWithinUlps(Energy.Of(value, (EnergyUnit)from), (EnergyUnit)to, expected, MAX_ULPS);
					break;
				default:
					throw new ArgumentOutOfRangeException(nameof(quantity), quantity, null);
			}
		}

		private static void AssertRoundTrip(string quantity, double value, string from, string to, long num, long den)
		{
			var bestRoundTrip = ExactArithmetic.Affine(ExactArithmetic.Affine(value, num, den), den, num);
			Assume.That(bestRoundTrip, Is.EqualTo(value), "An exact round-trip is not achievable with correctly rounded conversions for this value.");

			switch (quantity)
			{
				case "Length":
					AccuracyAssertHelper.AssertRoundTrip<Length, double, LengthUnit>(Length.Of(value, (LengthUnit)from), (LengthUnit)to);
					break;
				case "Mass":
					AccuracyAssertHelper.AssertRoundTrip<Mass, double, MassUnit>(Mass.Of(value, (MassUnit)from), (MassUnit)to);
					break;
				case "Time":
					AccuracyAssertHelper.AssertRoundTrip<Time, double, TimeUnit>(Time.Of(value, (TimeUnit)from), (TimeUnit)to);
					break;
				case "Velocity":
					AccuracyAssertHelper.AssertRoundTrip<Velocity, double, VelocityUnit>(Velocity.Of(value, (VelocityUnit)from), (VelocityUnit)to);
					break;
				case "Acceleration":
					AccuracyAssertHelper.AssertRoundTrip<Acceleration, double, AccelerationUnit>(Acceleration.Of(value, (AccelerationUnit)from), (AccelerationUnit)to);
					break;
				case "AbsorbedDose":
					AccuracyAssertHelper.AssertRoundTrip<AbsorbedDose, double, AbsorbedDoseUnit>(AbsorbedDose.Of(value, (AbsorbedDoseUnit)from), (AbsorbedDoseUnit)to);
					break;
				case "Energy":
					AccuracyAssertHelper.AssertRoundTrip<Energy, double, EnergyUnit>(Energy.Of(value, (EnergyUnit)from), (EnergyUnit)to);
					break;
				default:
					throw new ArgumentOutOfRangeException(nameof(quantity), quantity, null);
			}
		}
	}
}
