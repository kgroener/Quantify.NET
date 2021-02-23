using Apocalibs.Units.Types.Mechanics.Pressures;
using Apocalibs.Units.Types.Metadata.Mechanics.Pressures.Offsets.Contract;

namespace Apocalibs.Units.Types.Metadata.Mechanics.Pressures.Offsets
{
    public readonly struct Absolute : IPressureOffset
    {
        public string FullName => "absolute";
        public string Postfix => "(a)";

        public Pressure Value => new Pressure(0, "Pa");
    }
}