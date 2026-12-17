namespace Quantify.NET.SourceGenerator.Models
{
    internal class QuantityToGenerate
    {
        public string? Name { get; internal set; }
        public string? Declaration { get; internal set; }
        public string? HintName { get; internal set; }
        public string? Namespace { get; internal set; }
        public string? TSelf { get; internal set; }
        public string? TValue { get; internal set; }
        public string? TOtherSelf { get; internal set; }
        public bool IncludeGenericQuantityMethods { get; internal set; }
        public string? TUnit { get; internal set; }
        public string? TDelta { get; set; }
        public string? TDeltaUnit { get; set; }
        public bool IsDeltaUnitProvidedByUnit { get; set; }
        public bool IsLinear { get; set; }
        public string? TRatio { get; set; }
        public string? UnitNamespace { get; internal set; }
        public string? UnitName { get; internal set; }
        public string? TValueConstraints { get; set; }
        public string? GenericQuantityType { get; internal set; }
        public string? NonGenericQuantityType { get; internal set; }
        public int ParsePriority { get; internal set; }
        public QuantityBuilderPath[] BuilderPaths { get; internal set; } = System.Array.Empty<QuantityBuilderPath>();
    }
}
