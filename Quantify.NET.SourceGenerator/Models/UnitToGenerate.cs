namespace Quantify.NET.SourceGenerator.Models
{
    internal class UnitToGenerate
    {
        public UnitToGenerate()
        {
            NonPrefixableUnits = [];
            PrefixableUnits = [];
            NonCompositeUnits = [];
            AliasUnits = new Dictionary<string, List<(string, string?)>>();
            Compositions = [];
            UnitNames = [];
        }

        public string? Name { get; internal set; }
        public string? Namespace { get; internal set; }

        public string[] NonPrefixableUnits { get; internal set; }
        public string[] PrefixableUnits { get; internal set; }
        public IReadOnlyDictionary<string, List<(string Abbreviation, string? Name)>> AliasUnits { get; internal set; }
        public string? ValueType { get; internal set; }
        public string[] NonCompositeUnits { get; internal set; }
        public string[][] Compositions { get; internal set; }
        public Dictionary<string, (string Abbreviation, string? Name)> UnitNames { get; internal set; }
    }
}
