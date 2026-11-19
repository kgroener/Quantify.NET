namespace Quantify.NET.SourceGenerator.Models
{
    internal sealed class QuantityBuilderPath
    {
        public string[] Segments { get; internal set; } = System.Array.Empty<string>();
        public string UnitExpression { get; internal set; } = string.Empty;
        public string? PrefixedUnitExpressionFormat { get; internal set; }
    }
}
