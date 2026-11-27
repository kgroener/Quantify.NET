using System.Globalization;
using System.Numerics;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace PrecisionShowcase.Experiments
{
    /// <summary>
    /// Accumulates a small step many times, e.g. an odometer adding up 10 cm increments.
    /// Every addition rounds a little, and the rounding errors pile up.
    /// </summary>
    internal sealed class AccumulationExperiment : IExperiment
    {
        private const int Iterations = 100_000;

        public string Title => $"Accumulate 10 cm {Iterations:N0} times";

        public string Expected => "10";

        public string Unit => "km";

        public TValue Run<TValue>() where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
        {
            var step = Length<TValue>.Of(TValue.Parse("10", NumberStyles.Float, CultureInfo.InvariantCulture), LengthUnit.Centi.Meter);
            var total = Length<TValue>.Of(TValue.Zero, LengthUnit.Kilo.Meter);

            for (int i = 0; i < Iterations; i++)
            {
                total += step;
            }

            return total.Value;
        }
    }
}
