namespace Quantify.NET.SourceGenerator.Models
{
    internal sealed class QuantityBuilderPath
    {
        public string[] Segments { get; internal set; } = System.Array.Empty<string>();
        public string UnitExpression { get; internal set; } = string.Empty;
        public string? PrefixedUnitExpressionFormat { get; internal set; }

        /// <summary>
        /// A single expression resolving the prefixed unit for the builder's runtime prefix (e.g.
        /// <c>ImpulseUnit.GetPrefixedUnits(_prefix).Newton.Second</c>), used instead of one branch per prefix when available.
        /// </summary>
        public string? PrefixedUnitLookupExpression { get; internal set; }
    }
}
