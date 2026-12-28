using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using Quantify.NET.Extensions.Builders;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using Length = Quantify.NET.Quantities.Length;

namespace Quantify.NET.Tests.Quantities
{
    public class RatioScalingTests
    {
        [Test]
        public void Multiply_QuantityByRatio_ScalesValueAndKeepsUnit()
        {
            var length = Length.Of(10, LengthUnit.Kilo.Meter);

            Length result = length * Ratio.Of(25, RatioUnit.Percent);

            Assert.That(result.Value, Is.EqualTo(2.5d).Within(1).Ulps);
            Assert.That(result.Unit, Is.EqualTo(LengthUnit.Kilo.Meter));
        }

        [Test]
        public void Multiply_RatioByQuantity_ScalesValueAndKeepsUnit()
        {
            var mass = Mass.Of(200, MassUnit.Gram);

            Mass result = Ratio.Of(150, RatioUnit.PartsPerMillion) * mass;

            Assert.That(result.Value, Is.EqualTo(0.03d).Within(1).Ulps);
            Assert.That(result.Unit, Is.EqualTo(MassUnit.Gram));
        }

        [Test]
        public void Multiply_GenericQuantityByGenericRatio_ScalesValueAndKeepsUnit()
        {
            var length = Length<float>.Of(10, LengthUnit.Meter);

            Length<float> result = length * Ratio<float>.Of(2, RatioUnit.ToOne);
            Length<float> commuted = Ratio<float>.Of(2, RatioUnit.ToOne) * length;

            Assert.That(result.Value, Is.EqualTo(20f));
            Assert.That(commuted.Value, Is.EqualTo(20f));
            Assert.That(result.Unit, Is.EqualTo(LengthUnit.Meter));
        }

        [Test]
        public void Multiply_QuantityByRatioOfQuantities_UsesUnitlessRatio()
        {
            Ratio<double> ratio = Length.Of(1, LengthUnit.Centi.Meter) / Length.Of(2, LengthUnit.Meter);

            Mass result = Mass.Of(1000, MassUnit.Kilo.Gram) * ratio;

            Assert.That(result.Value, Is.EqualTo(5d).Within(1).Ulps);
            Assert.That(result.Unit, Is.EqualTo(MassUnit.Kilo.Gram));
        }

        [Test]
        public void Multiply_QuantityByRatioBuilder_ScalesValue()
        {
            Length result = Length.Of(10, LengthUnit.Meter) * 25d.Percent;

            Assert.That(result.Value, Is.EqualTo(2.5d).Within(1).Ulps);
        }

        [Test]
        public void Multiply_RatioByRatio_ScalesValueAndKeepsLeftUnit()
        {
            Ratio result = Ratio.Of(50, RatioUnit.Percent) * Ratio.Of(20, RatioUnit.Percent);

            Assert.That(result.Value, Is.EqualTo(10d).Within(1).Ulps);
            Assert.That(result.Unit, Is.EqualTo(RatioUnit.Percent));
        }

        [Test]
        public void Multiply_DeltaQuantityByRatio_ScalesValue()
        {
            var difference = TemperatureDifference.Of(20, TemperatureDifferenceUnit.DegreesCelsius);

            TemperatureDifference result = difference * Ratio.Of(50, RatioUnit.Percent);

            Assert.That(result.Value, Is.EqualTo(10d).Within(1).Ulps);
        }

        [Test]
        public void Divide_QuantityByRatio_ScalesValueAndKeepsUnit()
        {
            var length = Length.Of(10, LengthUnit.Kilo.Meter);

            Length result = length / Ratio.Of(25, RatioUnit.Percent);

            Assert.That(result.Value, Is.EqualTo(40d).Within(1).Ulps);
            Assert.That(result.Unit, Is.EqualTo(LengthUnit.Kilo.Meter));
        }

        [Test]
        public void Divide_GenericQuantityByGenericRatio_ScalesValueAndKeepsUnit()
        {
            var length = Length<float>.Of(10, LengthUnit.Meter);

            Length<float> result = length / Ratio<float>.Of(4, RatioUnit.ToOne);

            Assert.That(result.Value, Is.EqualTo(2.5f));
            Assert.That(result.Unit, Is.EqualTo(LengthUnit.Meter));
        }

        [Test]
        public void Divide_QuantityByRatioOfQuantities_UsesUnitlessRatio()
        {
            Ratio<double> ratio = Length.Of(1, LengthUnit.Centi.Meter) / Length.Of(2, LengthUnit.Meter);

            Mass result = Mass.Of(5, MassUnit.Kilo.Gram) / ratio;

            Assert.That(result.Value, Is.EqualTo(1000d).Within(1).Ulps);
            Assert.That(result.Unit, Is.EqualTo(MassUnit.Kilo.Gram));
        }

        [Test]
        public void Divide_QuantityByRatioBuilder_ScalesValue()
        {
            Mass result = Mass.Of(30, MassUnit.Gram) / 150d.PartsPerMillion;

            Assert.That(result.Value, Is.EqualTo(200000d).Within(1).Ulps);
        }

        [Test]
        public void Divide_MultipliedQuantityByRatio_RestoresOriginal()
        {
            var length = Length.Of(7, LengthUnit.Meter);
            var ratio = Ratio.Of(35, RatioUnit.Percent);

            Length result = length * ratio / ratio;

            Assert.That(result.Value, Is.EqualTo(7d).Within(1).Ulps);
        }

        [Test]
        public void Divide_DeltaQuantityByRatio_ScalesValue()
        {
            var difference = TemperatureDifference.Of(20, TemperatureDifferenceUnit.DegreesCelsius);

            TemperatureDifference result = difference / Ratio.Of(50, RatioUnit.Percent);

            Assert.That(result.Value, Is.EqualTo(40d).Within(1).Ulps);
        }

        [TestCaseSource(nameof(GetQuantityTypes))]
        public void RatioScaling_OnlyAvailableOnLinearQuantities(Type quantityType)
        {
            Type quantityInterface = quantityType.GetInterfaces()
                .Single(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IQuantity<,,,,>));
            Type[] arguments = quantityInterface.GetGenericArguments();
            Type valueType = arguments[1];
            bool isLinear = arguments[3] == quantityType;
            Type ratioType = valueType == typeof(double) && !quantityType.IsGenericType
                ? typeof(Ratio)
                : typeof(Ratio<>).MakeGenericType(valueType);

            MethodInfo multiply = GetOperator("op_Multiply", quantityType, quantityType, ratioType);
            MethodInfo commutedMultiply = GetOperator("op_Multiply", quantityType, ratioType, quantityType);
            MethodInfo divide = GetOperator("op_Division", quantityType, quantityType, ratioType);

            Assert.That(multiply is not null, Is.EqualTo(isLinear), $"{quantityType} * {ratioType}");
            Assert.That(commutedMultiply is not null, Is.EqualTo(isLinear), $"{ratioType} * {quantityType}");

            // Ratio / Ratio is the division of two quantities of the same type, which results in a (composite) ratio
            if (ratioType != quantityType)
            {
                Assert.That(divide is not null, Is.EqualTo(isLinear), $"{quantityType} / {ratioType}");
                Assert.That(divide?.ReturnType, isLinear ? Is.EqualTo(quantityType) : Is.Null, $"{quantityType} / {ratioType}");
            }
        }

        private static MethodInfo GetOperator(string name, Type declaringType, Type left, Type right)
        {
            return declaringType.GetMethod(name, BindingFlags.Public | BindingFlags.Static, [left, right]);
        }

        private static Type[] GetQuantityTypes()
        {
            return [.. typeof(Length).Assembly.GetTypes()
                .Where(t => t.IsValueType && t.Namespace == typeof(Length).Namespace)
                .Where(t => t.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IQuantity<,,,,>)))
                .Select(t => t.IsGenericTypeDefinition ? CloseGenericQuantity(t) : t)];
        }

        private static Type CloseGenericQuantity(Type genericQuantity)
        {
            Type[] arguments = [.. genericQuantity.GetGenericArguments().Select((_, index) => SelectGenericType(index))];

            return genericQuantity.MakeGenericType(arguments);

            Type SelectGenericType(int index)
            {
                if (index == 0)
                {
                    return typeof(double);
                }

                if (genericQuantity.Name == "Pressure`2" && index == 1)
                {
                    return typeof(Gauge);
                }

                if ((genericQuantity.Name == "VolumeFlow`2" || genericQuantity.Name == "Volume`2") && index == 1)
                {
                    return typeof(StandardConditions);
                }
                
                throw new InvalidOperationException($"Unknown generic type for {genericQuantity} at index {index}");
            }
        }
    }
}
