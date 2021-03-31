using Apocalibs.Units.Quantities.Offsets.Contracts;

namespace Apocalibs.Units.Quantities.Offsets
{
    public readonly struct Gauge : IPressureOffset
    {
        public string FullName => "gauge";
        public string Postfix => "(g)";

        public Pressure Value => new Pressure(1, PressureUnit.Atmosphere);
    }
}