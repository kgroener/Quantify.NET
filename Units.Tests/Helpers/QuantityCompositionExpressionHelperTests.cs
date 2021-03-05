using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Apocalibs.Units.Helpers;
using Apocalibs.Units.Metadata.Geometry;
using Apocalibs.Units.Metadata.Mechanics;
using Apocalibs.Units.Metadata.Mechanics.Pressures;
using Apocalibs.Units.Metadata.SI;
using Apocalibs.Units.Quantities;
using NUnit.Framework;

namespace Apocalibs.Units.Tests.Helpers
{
    public class QuantityCompositionExpressionHelperTests
    {
        [Test]
        public void Test_QuantityComposition_SingleQuantity_CorrectResult()
        {
            var quantityComposition = QuantityCompositionExpressionHelper.ProcessCompositionExpression((c) => c.Length);

            Assert.AreEqual(1, quantityComposition.Length);
            
            Assert.IsInstanceOf<LengthMetadata>(quantityComposition[0].Metadata);

            Assert.AreEqual(1, quantityComposition[0].Power);
        }

        [Test]
        public void Test_QuantityComposition_ComplexQuantityWithPower_CorrectResult()
        {
            var quantityComposition = QuantityCompositionExpressionHelper.ProcessCompositionExpression((c) => c.Mass / (c.Length * (c.Time^2)));
            
            Assert.AreEqual(3, quantityComposition.Length);

            Assert.IsInstanceOf<MassMetadata>(quantityComposition[0].Metadata);
            Assert.IsInstanceOf<LengthMetadata>(quantityComposition[1].Metadata);
            Assert.IsInstanceOf<TimeMetadata>(quantityComposition[2].Metadata);

            Assert.AreEqual(1, quantityComposition[0].Power);
            Assert.AreEqual(-1, quantityComposition[1].Power);
            Assert.AreEqual(-2, quantityComposition[2].Power);
        }

        [Test]
        public void Test_QuantityComposition_ComplexQuantity_CorrectResult()
        {
            var quantityComposition = QuantityCompositionExpressionHelper.ProcessCompositionExpression((c) => c.Force / c.Area);

            Assert.AreEqual(2, quantityComposition.Length);

            Assert.IsInstanceOf<ForceMetadata>(quantityComposition[0].Metadata);
            Assert.IsInstanceOf<AreaMetadata>(quantityComposition[1].Metadata);

            Assert.AreEqual(1, quantityComposition[0].Power);
            Assert.AreEqual(-1, quantityComposition[1].Power);
        }
    }
}
