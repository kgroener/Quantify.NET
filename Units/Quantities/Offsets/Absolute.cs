using Apocalibs.Units.Metadata.Models;
using Apocalibs.Units.Quantities.Offsets.Contracts;

namespace Apocalibs.Units.Quantities.Offsets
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