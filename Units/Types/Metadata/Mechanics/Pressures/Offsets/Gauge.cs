using Apocalibs.Units.Types.Mechanics.Pressures;
using Apocalibs.Units.Types.Metadata.Mechanics.Pressures.Offsets.Contract;

namespace Apocalibs.Units.Types.Metadata.Mechanics.Pressures.Offsets
{
    public readonly struct Gauge : IPressureOffset
    {
        public string FullName => "gauge";
        public string Postfix => "(g)";

        public Pressure Value => new Pressure(1, "atm");
    }
}