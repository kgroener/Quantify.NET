using System.Numerics;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace PrecisionShowcase.Experiments
{
    /// <summary>
    /// Converts a length through a chain of imperial units and back, many times over.
    /// All factors (1 mi = 1609.344 m, 1 yd = 0.9144 m, ...) are exact, so the round trip should be lossless.
    /// </summary>
    internal sealed class RoundTripConversionExperiment : IExperiment
    {
        private const int RoundTrips = 1_000;

        public string Title => $"1 km → mi → yd → ft → in → km, {RoundTrips:N0} round trips";

        public string Expected => "1";

        public string Unit => "km";

        public TValue Run<TValue>() where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
        {
            var length = Length<TValue>.Of(TValue.One, LengthUnit.Kilo.Meter);

            for (int i = 0; i < RoundTrips; i++)
            {
                length = length
                    .ConvertTo(LengthUnit.Mile)
                    .ConvertTo(LengthUnit.Yard)
                    .ConvertTo(LengthUnit.Foot)
                    .ConvertTo(LengthUnit.Inch)
                    .ConvertTo(LengthUnit.Kilo.Meter);
            }

            return length.Value;
        }
    }
}
