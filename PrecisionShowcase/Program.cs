using System.Globalization;
using PrecisionShowcase;
using PrecisionShowcase.Experiments;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("Quantify.NET - Precision showcase");
Console.WriteLine("=================================");
Console.WriteLine("Every quantity is generic over its numeric backing type: Length<float>, Length<double>, Length<Rational128>, ...");
Console.WriteLine("Each experiment below runs the exact same code for every backing type and compares the outcome with the");
Console.WriteLine("known exact answer. Binary floating-point types round on (almost) every operation, the rational types keep");
Console.WriteLine("exact fractions for as long as numerator and denominator fit in their integer size.");
Console.WriteLine();

ExperimentRunner.PrintBackingTypes();

IExperiment[] experiments =
[
    new DecimalSumExperiment(),
    new AccumulationExperiment(),
    new RoundTripConversionExperiment(),
    new LightYearExperiment(),
    new CancellationExperiment(),
];

for (int i = 0; i < experiments.Length; i++)
{
    ExperimentRunner.Run(i + 1, experiments[i]);
}

Console.WriteLine("Legend: green = exact, yellow = rounded, red = out of range for the backing type.");
