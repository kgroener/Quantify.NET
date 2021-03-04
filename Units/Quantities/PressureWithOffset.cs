using Apocalibs.Units.Metadata.Mechanics.Pressures.Offsets.Contract;

namespace Apocalibs.Units.Quantities
{
    public readonly partial struct Pressure<TOffset>
    {
        static Pressure()
        {
            Offset = new TOffset();
        }

        public Pressure(Pressure p) : this(p.Value - Offset.Value.AsUnit(p.Unit).Value, $"{p.Unit} {Offset.Postfix}")
        {
        }

        public static TOffset Offset { get; }

        public static implicit operator Pressure(Pressure<TOffset> p)
        {
            var unitWithoutPostfix = p.Unit.Replace(Offset.Postfix, string.Empty).Trim();

            return new Pressure(p.Value, unitWithoutPostfix) + Offset.Value;
        }

        public Pressure<TOffsetOther> AsUnit<TOffsetOther>(string unit) where TOffsetOther : IPressureOffset, new()
        {
            var pressureInOtherOffset = new Pressure<TOffsetOther>(this);
            return pressureInOtherOffset.AsUnit(unit);
        }
    }
}