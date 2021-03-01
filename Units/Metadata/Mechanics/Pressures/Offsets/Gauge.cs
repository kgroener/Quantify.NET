using Apocalibs.Units.Metadata.Mechanics.Pressures.Offsets.Contract;
using Apocalibs.Units.Quantities.Mechanics.Pressures;

namespace Apocalibs.Units.Metadata.Mechanics.Pressures.Offsets
{
    public readonly struct Gauge : IPressureOffset
    {
        public string FullName => "gauge";
        public string Postfix => "(g)";

        public Pressure Value => new Pressure(1, "atm");
    }
}