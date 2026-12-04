using System.Globalization;
using System.Numerics;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace PrecisionShowcase.Experiments
{
    /// <summary>
    /// Multiplies the speed of light by a Julian year. By definition this is exactly one light-year,
    /// but the intermediate value (9,460,730,472,580,800 m) needs a lot of significant digits.
    /// </summary>
    internal sealed class LightYearExperiment : IExperiment
    {
        public string Title => "299,792,458 m/s × 365.25 d, in light-years";

        public string Expected => "1";

        public string Unit => "ly";

        public TValue Run<TValue>() where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
        {
            var speedOfLight = Velocity<TValue>.Of(TValue.Parse("299792458", NumberStyles.Float, CultureInfo.InvariantCulture), VelocityUnit.Meter.Per.Second);
            var julianYear = Time<TValue>.Of(TValue.Parse("365.25", NumberStyles.Float, CultureInfo.InvariantCulture), TimeUnit.Day);

            Length<TValue> distance = speedOfLight * julianYear;

            return distance.ConvertTo(LengthUnit.LightYear).Value;
        }
    }
}
