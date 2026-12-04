namespace Quantify.NET.SourceGenerator.Models
{
    internal class UnitCompositionsToGenerate
    {
        public UnitCompositionsToGenerate()
        {
            Name = string.Empty;
            Compositions = [];
        }

        public string Name { get; internal set; }
        public string? Namespace { get; internal set; }

        /// <summary>
        /// The fully qualified component types of every composition the unit can be created from, including inherited ones.
        /// </summary>
        public string[][] Compositions { get; internal set; }
    }
}
