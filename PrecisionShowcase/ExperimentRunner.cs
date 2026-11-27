using System.Diagnostics;
using System.Globalization;
using System.Numerics;
using PrecisionShowcase.Experiments;
using Quantify.NET.Numerics;

namespace PrecisionShowcase
{
    /// <summary>
    /// Runs an <see cref="IExperiment"/> for every supported backing type and prints the results as a table.
    /// </summary>
    internal static class ExperimentRunner
    {
        private const int TypeColumnWidth = 12;
        private const int ResultColumnWidth = 32;
        private const int ErrorColumnWidth = 14;
        private const int TimeColumnWidth = 12;

        public static void Run(int number, IExperiment experiment)
        {
            Console.WriteLine($"{number}. {experiment.Title}");
            Console.WriteLine($"   Expected: {experiment.Expected} {experiment.Unit}");
            Console.WriteLine();
            Console.WriteLine($"   {"Type",-TypeColumnWidth}{"Result (" + experiment.Unit + ")",-ResultColumnWidth}{"Rel. error",ErrorColumnWidth}{"Time",TimeColumnWidth}");
            Console.WriteLine($"   {new string('-', TypeColumnWidth + ResultColumnWidth + ErrorColumnWidth + TimeColumnWidth)}");

            Measure<Half>("Half", experiment);
            Measure<float>("float", experiment);
            Measure<double>("double", experiment);
            Measure<Rational32>("Rational32", experiment);
            Measure<Rational64>("Rational64", experiment);
            Measure<Rational128>("Rational128", experiment);
            Measure<Rational256>("Rational256", experiment);

            Console.WriteLine();
        }

        public static void PrintBackingTypes()
        {
            Console.WriteLine("Backing types");
            Console.WriteLine($"   {"Type",-TypeColumnWidth}{"Representation",-44}{"Min value",14}{"Max value",14}{"Epsilon",14}");
            Console.WriteLine($"   {new string('-', TypeColumnWidth + 44 + 14 + 14 + 14)}");
            PrintBackingType<Half>("Half", "IEEE 754 binary, 11-bit significand");
            PrintBackingType<float>("float", "IEEE 754 binary, 24-bit significand");
            PrintBackingType<double>("double", "IEEE 754 binary, 53-bit significand");
            PrintBackingType<Rational32>("Rational32", "32-bit numerator / denominator × 2^exponent");
            PrintBackingType<Rational64>("Rational64", "64-bit numerator / denominator × 2^exponent");
            PrintBackingType<Rational128>("Rational128", "128-bit numerator / denominator × 2^exponent");
            PrintBackingType<Rational256>("Rational256", "256-bit numerator / denominator × 2^exponent");
            Console.WriteLine();
        }

        private static void PrintBackingType<TValue>(string typeName, string representation)
            where TValue : struct, IFloatingPointIeee754<TValue>, IMinMaxValue<TValue>
        {
            double min = double.CreateSaturating(TValue.MinValue);
            string minValue = double.IsFinite(min)
                ? min.ToString("0.0E+0", CultureInfo.InvariantCulture)
                : TValue.MinValue.ToString("E1", CultureInfo.InvariantCulture);
            double max = double.CreateSaturating(TValue.MaxValue);
            string maxValue = double.IsFinite(max)
                ? max.ToString("0.0E+0", CultureInfo.InvariantCulture)
                : TValue.MaxValue.ToString("E1", CultureInfo.InvariantCulture);
            double epsilon = double.CreateSaturating(TValue.Epsilon);
            // Epsilons below the double range underflow to zero, so format those exactly
            string epsilonValue = epsilon != 0 && double.IsFinite(epsilon)
                ? epsilon.ToString("0.0E+0", CultureInfo.InvariantCulture)
                : TValue.Epsilon.ToString("E1", CultureInfo.InvariantCulture);
            Console.WriteLine($"   {typeName,-TypeColumnWidth}{representation,-44}{minValue,14}{maxValue,14}{epsilonValue,14}");
        }

        private static void Measure<TValue>(string typeName, IExperiment experiment)
            where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
        {
            // Warm up once so the timing does not include JIT compilation.
            Execute<TValue>(experiment);

            var stopwatch = Stopwatch.StartNew();
            var (result, failure) = Execute<TValue>(experiment);
            stopwatch.Stop();

            string resultText = failure ?? result.ToString("G17", CultureInfo.InvariantCulture);
            string errorText = failure is not null ? "-" : TValue.IsFinite(result) ? FormatRelativeError(result, experiment.Expected) : "overflow";

            Console.ForegroundColor = errorText switch
            {
                "exact" => ConsoleColor.Green,
                "overflow" or "-" => ConsoleColor.Red,
                _ => ConsoleColor.Yellow,
            };
            Console.WriteLine($"   {typeName,-TypeColumnWidth}{Truncate(resultText, ResultColumnWidth - 1),-ResultColumnWidth}{errorText,ErrorColumnWidth}{FormatTime(stopwatch.Elapsed),TimeColumnWidth}");
            Console.ResetColor();
        }

        private static (TValue Result, string? Failure) Execute<TValue>(IExperiment experiment)
            where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
        {
            try
            {
                return (experiment.Run<TValue>(), null);
            }
            catch (Exception ex) when (ex is OverflowException or ArithmeticException)
            {
                return (default, ex.GetType().Name);
            }
        }

        /// <summary>
        /// Compares the result exactly by lifting both the result and the expected value into a <see cref="Rational256"/>.
        /// Every float, double and smaller rational value is exactly representable as a <see cref="Rational256"/>,
        /// so the error itself is not distorted by rounding.
        /// </summary>
        private static string FormatRelativeError<TValue>(TValue result, string expected)
            where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
        {
            var exactExpected = Rational256.Parse(expected, CultureInfo.InvariantCulture);
            var exactResult = ConvertExactly<TValue, Rational256>(result);
            var relativeError = Abs((exactResult - exactExpected) / exactExpected);

            return relativeError == Rational256.Zero
                ? "exact"
                : ((double)relativeError).ToString("0.0E+0", CultureInfo.InvariantCulture);
        }

        private static TTo ConvertExactly<TFrom, TTo>(TFrom value)
            where TFrom : INumberBase<TFrom>
            where TTo : INumberBase<TTo>
        {
            return TTo.CreateChecked(value);
        }

        private static T Abs<T>(T value) where T : INumberBase<T>
        {
            return T.Abs(value);
        }

        private static string FormatTime(TimeSpan elapsed)
        {
            return elapsed.TotalMilliseconds >= 1
                ? $"{elapsed.TotalMilliseconds:F1} ms"
                : $"{elapsed.TotalMicroseconds:F1} µs";
        }

        private static string Truncate(string text, int maxLength)
        {
            return text.Length <= maxLength ? text : text[..(maxLength - 1)] + "…";
        }
    }
}
