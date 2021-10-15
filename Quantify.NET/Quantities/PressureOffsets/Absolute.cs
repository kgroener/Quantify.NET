using Quantify.NET.Quantities.Metadata.Models;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Quantities.PressureOffsets.Contracts;

namespace Quantify.NET.Quantities.PressureOffsets
{
    public readonly struct Absolute : IPressureOffset
    {
        public string FullName => "absolute";
        public string Postfix => "(a)";

        public Pressure Value => new Pressure(0, PressureUnit.Pascal);
        public string FormatUnitAbbreviation(string abbreviation, UnitMetadataFlags definition, string format = null)
        {
            return $"{abbreviation} {Postfix}";
        }

        public string FormatUnitName(string name, UnitMetadataFlags definition, string format = null)
        {
            return $"{name} {FullName}";
        }
    }
}