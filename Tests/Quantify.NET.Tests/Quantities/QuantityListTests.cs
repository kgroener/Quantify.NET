using NUnit.Framework;
using Quantify.NET.Quantities;
using System;
using System.Collections.Generic;

namespace Quantify.NET.Tests.Quantities
{
    /// <summary>
    /// Tests for the generated <see cref="QuantityList"/> registry.
    /// </summary>
    public class QuantityListTests
    {
        [Test]
        public void GetQuantities_CannotBeMutatedThroughIList()
        {
            var quantities = QuantityList.GetQuantities();
            var count = quantities.Count;

            Assert.That(quantities, Is.InstanceOf<IList<QuantityList.Quantity>>());
            var list = (IList<QuantityList.Quantity>)quantities;

            Assert.Multiple(() =>
            {
                Assert.That(list.IsReadOnly, Is.True);
                Assert.Throws<NotSupportedException>(() => list.Clear());
                Assert.Throws<NotSupportedException>(() => list.RemoveAt(0));
                Assert.Throws<NotSupportedException>(() => list[0] = list[1]);
                Assert.That(QuantityList.GetQuantities(), Has.Count.EqualTo(count));
            });
        }
    }
}
