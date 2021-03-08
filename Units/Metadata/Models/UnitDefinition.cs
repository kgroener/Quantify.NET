namespace Apocalibs.Units.Metadata.Models
{
    internal class UnitDefinition
    {
        public UnitDefinition(
            string fullName,
            double factorToSI,
            double preFactorOffset = 0,
            double postFactorOffset = 0,
            UnitMetadataFlags flags = UnitMetadataFlags.None)
        {
            FullName = fullName;
            PreFactorOffset = preFactorOffset;
            PostFactorOffset = postFactorOffset;
            FactorToSI = factorToSI;
            //ConvertToSI = convertToSI;
            //ConvertFromSI = convertFromSI;
            Flags = flags;
        }

        public double FactorToSI { get; }

        //public Func<double, double> ConvertFromSI { get; }
        //public Func<double, double> ConvertToSI { get; }
        public UnitMetadataFlags Flags { get; }

        public string FullName { get; }
        public double PostFactorOffset { get; }
        public double PreFactorOffset { get; }
        //public double? Interval { get; }
    }
}