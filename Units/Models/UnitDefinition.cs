using System;

namespace Apocalibs.Units.Models
{
    internal class UnitDefinition
    {
        public UnitDefinition(string fullName, UnitMetadataFlags flags, Func<double, double> convertToSI, Func<double, double> convertFromSI)
        {
            FullName = fullName;
            ConvertToSI = convertToSI;
            ConvertFromSI = convertFromSI;
            Flags = flags;
        }

        public Func<double, double> ConvertFromSI { get; }
        public Func<double, double> ConvertToSI { get; }
        public UnitMetadataFlags Flags { get; }
        public string FullName { get; }
    }
}