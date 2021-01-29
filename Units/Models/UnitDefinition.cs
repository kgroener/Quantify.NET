using System;

namespace Apocalibs.Units.Models
{
    internal class UnitDefinition
    {
        public UnitDefinition(string symbol, string fullName, UnitMetadataFlags flags, Func<double, double> convertToSI, Func<double, double> convertFromSI)
        {
            Symbol = symbol ?? fullName;
            FullName = fullName;
            ConvertToSI = convertToSI;
            ConvertFromSI = convertFromSI;
            Flags = flags;
        }

        public Func<double, double> ConvertFromSI { get; }
        public Func<double, double> ConvertToSI { get; }
        public UnitMetadataFlags Flags { get; }
        public string FullName { get; }
        public string Symbol { get; }
    }
}