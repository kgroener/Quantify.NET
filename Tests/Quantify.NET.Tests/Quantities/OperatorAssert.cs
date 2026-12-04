using NUnit.Framework;
using Quantify.NET.Quantities.Base.Contracts;

namespace Quantify.NET.Tests.Quantities
{
    internal static class OperatorAssert
    {
        public static void IsExpected(IQuantity<double> result, double expectedValue, string expectedUnit)
        {
            Assert.That(result.Value, Is.EqualTo(expectedValue).Within(1e-9).Percent);
            Assert.That(result.Unit, Is.EqualTo(expectedUnit));
        }
    }
}
