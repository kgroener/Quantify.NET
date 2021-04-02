using Apocalibs.Units.Metadata.Models;
using Apocalibs.Units.Quantities.Offsets.Contracts;

namespace Apocalibs.Units.Quantities.Offsets
{
    public readonly struct Gauge : IPressureOffset
    {
        public string FullName => "gauge";
        public string Postfix => "(g)";

        public Pressure Value => new Pressure(1, PressureUnit.Atmosphere);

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