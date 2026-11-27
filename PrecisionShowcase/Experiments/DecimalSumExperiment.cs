using System.Globalization;
using System.Numerics;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace PrecisionShowcase.Experiments
{
    /// <summary>
    /// The classic floating-point surprise, but with quantities: 0.1 m + 0.2 m.
    /// </summary>
    internal sealed class DecimalSumExperiment : IExperiment
    {
        public string Title => "0.1 m + 0.2 m";

        public string Expected => "0.3";

        public string Unit => "m";

        public TValue Run<TValue>() where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
        {
            var a = Length<TValue>.Of(TValue.Parse("0.1", NumberStyles.Float, CultureInfo.InvariantCulture), LengthUnit.Meter);
            var b = Length<TValue>.Of(TValue.Parse("0.2", NumberStyles.Float, CultureInfo.InvariantCulture), LengthUnit.Meter);

            return (a + b).Value;
        }
    }
}
