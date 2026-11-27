using System.Numerics;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace PrecisionShowcase.Experiments
{
    /// <summary>
    /// Adds a tiny length to a huge one and subtracts the huge one again (catastrophic cancellation).
    /// The sum is kept in astronomical units, so the micrometre has to survive next to 1.5 × 10¹⁴ µm.
    /// </summary>
    internal sealed class CancellationExperiment : IExperiment
    {
        public string Title => "(1 AU + 1 µm) − 1 AU, in micrometres";

        public string Expected => "1";

        public string Unit => "µm";

        public TValue Run<TValue>() where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
        {
            var astronomicalUnit = Length<TValue>.Of(TValue.One, LengthUnit.AstronomicalUnit);
            var micrometre = Length<TValue>.Of(TValue.One, LengthUnit.Micro.Meter);

            Length<TValue> difference = astronomicalUnit + micrometre - astronomicalUnit;

            return difference.ConvertTo(LengthUnit.Micro.Meter).Value;
        }
    }
}
