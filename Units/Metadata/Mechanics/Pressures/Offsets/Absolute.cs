using Apocalibs.Units.Metadata.Mechanics.Pressures.Offsets.Contract;
using Apocalibs.Units.Quantities.Mechanics.Pressures;

namespace Apocalibs.Units.Metadata.Mechanics.Pressures.Offsets
{
    public readonly struct Absolute : IPressureOffset
    {
        public string FullName => "absolute";
        public string Postfix => "(a)";

        public Pressure Value => new Pressure(0, "Pa");
    }
}