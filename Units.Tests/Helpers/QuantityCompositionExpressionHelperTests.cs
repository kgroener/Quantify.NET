using Quantify.NET.Helpers;
using Quantify.NET.Metadata.Geometry;
using Quantify.NET.Metadata.Mechanics;
using Quantify.NET.Metadata.SI;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.FluidMechanics;
using Quantify.NET.Quantities.FluidMechanics.Conditions;
using Quantify.NET.Quantities.FluidMechanics.Fluids;
using NUnit.Framework;

namespace Quantify.NET.Tests.Helpers
{
    public class QuantityCompositionExpressionHelperTests
    {
        private readonly int _power = 2;

        [Test]
        public void Test_QuantityComposition_GenericTypedQuantity_CorrectResult()
        {
            var quantityComposition = QuantityConversionHelper.ProcessCompositionExpression((c) => c.VolumeOf<Air, NormalConditions>() / c.Time, null);

            Assert.AreEqual(2, quantityComposition.Length);

            Assert.IsInstanceOf<VolumeMetadata<Air, NormalConditions>>(quantityComposition[0].Metadata);
            Assert.IsInstanceOf<TimeMetadata>(quantityComposition[1].Metadata);

            Assert.AreEqual(1, quantityComposition[0].Power);
            Assert.AreEqual(-1, quantityComposition[1].Power);
        }

        [Test]
        public void Test_QuantityComposition_ComplexQuantity_CorrectResult()
        {
            var quantityComposition = QuantityConversionHelper.ProcessCompositionExpression((c) => c.Force / c.Area, null);

            Assert.AreEqual(2, quantityComposition.Length);

            Assert.IsInstanceOf<ForceMetadata>(quantityComposition[0].Metadata);
            Assert.IsInstanceOf<AreaMetadata>(quantityComposition[1].Metadata);

            Assert.AreEqual(1, quantityComposition[0].Power);
            Assert.AreEqual(-1, quantityComposition[1].Power);
        }

        [Test]
        public void Test_QuantityComposition_ComplexQuantity_UsingField_CorrectResult()
        {
            var quantityComposition = QuantityConversionHelper.ProcessCompositionExpression((c) => c.Length ^ _power, this);

            Assert.AreEqual(1, quantityComposition.Length);

            Assert.IsInstanceOf<LengthMetadata>(quantityComposition[0].Metadata);

            Assert.AreEqual(2, quantityComposition[0].Power);
        }

        [Test]
        public void Test_QuantityComposition_ComplexQuantityWithPower_CorrectResult()
        {
            var quantityComposition = QuantityConversionHelper.ProcessCompositionExpression((c) => c.Mass / (c.Length * (c.Time ^ 2)), null);

            Assert.AreEqual(3, quantityComposition.Length);

            Assert.IsInstanceOf<MassMetadata>(quantityComposition[0].Metadata);
            Assert.IsInstanceOf<LengthMetadata>(quantityComposition[1].Metadata);
            Assert.IsInstanceOf<TimeMetadata>(quantityComposition[2].Metadata);

            Assert.AreEqual(1, quantityComposition[0].Power);
            Assert.AreEqual(-1, quantityComposition[1].Power);
            Assert.AreEqual(-2, quantityComposition[2].Power);
        }

        [Test]
        public void Test_QuantityComposition_SingleQuantity_CorrectResult()
        {
            var quantityComposition = QuantityConversionHelper.ProcessCompositionExpression((c) => c.Length, null);

            Assert.AreEqual(1, quantityComposition.Length);

            Assert.IsInstanceOf<LengthMetadata>(quantityComposition[0].Metadata);

            Assert.AreEqual(1, quantityComposition[0].Power);
        }
    }
}