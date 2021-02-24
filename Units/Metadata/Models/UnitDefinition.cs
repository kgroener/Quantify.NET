using System;

namespace Apocalibs.Units.Types.Metadata.Models
{
    internal class UnitDefinition
    {
        public UnitDefinition(string fullName, Func<double, double> convertToSI, Func<double, double> convertFromSI, UnitMetadataFlags flags = UnitMetadataFlags.None,
            double? interval = null)
        {
            FullName = fullName;
            ConvertToSI = convertToSI;
            ConvertFromSI = convertFromSI;
            Flags = flags;
            Interval = interval;
        }

        public Func<double, double> ConvertFromSI { get; }
        public Func<double, double> ConvertToSI { get; }
        public UnitMetadataFlags Flags { get; }
        public string FullName { get; }
        public double? Interval { get; }
    }
}