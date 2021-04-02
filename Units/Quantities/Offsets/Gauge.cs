using Quantify.NET.Metadata.Models;
using Quantify.NET.Quantities.Offsets.Contracts;

namespace Quantify.NET.Quantities.Offsets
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