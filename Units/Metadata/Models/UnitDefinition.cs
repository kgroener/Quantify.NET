namespace Apocalibs.Units.Metadata.Models
{
    public sealed class UnitDefinition
    {
        public UnitDefinition(
            string name,
            double factorToSI,
            double preFactorOffset = 0,
            double postFactorOffset = 0,
            UnitMetadataFlags flags = UnitMetadataFlags.None)
        {
            Name = name;
            PreFactorOffset = preFactorOffset;
            PostFactorOffset = postFactorOffset;
            FactorToSI = factorToSI;
            Flags = flags;
        }

        public double FactorToSI { get; }

        public UnitMetadataFlags Flags { get; }

        public string Name { get; }
        public double PostFactorOffset { get; }
        public double PreFactorOffset { get; }
    }
}