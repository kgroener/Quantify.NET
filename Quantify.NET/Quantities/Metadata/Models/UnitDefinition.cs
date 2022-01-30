namespace Quantify.NET.Quantities.Metadata.Models
{
    public sealed class UnitDefinition
    {
        public UnitDefinition(
            string name,
            double factorToSI,
            double preFactorOffset = 0,
            double postFactorOffset = 0,
            double? logarithmicScale = null,
            UnitMetadataFlags flags = UnitMetadataFlags.None)
        {
            Name = name;
            PreFactorOffset = preFactorOffset;
            PostFactorOffset = postFactorOffset;
            FactorToSI = factorToSI;
            LogarithmicScale = logarithmicScale;
            Flags = flags;
        }

        public double? LogarithmicScale { get; }

        public double FactorToSI { get; }

        public UnitMetadataFlags Flags { get; }

        public string Name { get; }
        public double PostFactorOffset { get; }
        public double PreFactorOffset { get; }
    }
}