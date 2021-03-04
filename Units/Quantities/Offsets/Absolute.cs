using Apocalibs.Units.Quantities.Offsets.Contract;

namespace Apocalibs.Units.Quantities.Offsets
{
    public readonly struct Absolute : IPressureOffset
    {
        public string FullName => "absolute";
        public string Postfix => "(a)";

        public Pressure Value => new Pressure(0, "Pa");
    }
}