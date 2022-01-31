using Quantify.NET.Quantities.PressureOffsets.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    public readonly partial struct Pressure<TOffset>
    {
        static Pressure()
        {
            Offset = new TOffset();
        }

        public Pressure(Pressure p) : this(p.Value - Offset.Value.AsUnit((PressureUnit)p.Unit).Value, (PressureUnit<TOffset>) $"{p.Unit} {Offset.Postfix}")
        {
        }

        public static TOffset Offset { get; }

        public static implicit operator Pressure(Pressure<TOffset> p)
        {
            var unitWithoutPostfix = p.Unit.ToString().Replace(Offset.Postfix, string.Empty).Trim();

            return new Pressure(p.Value, (PressureUnit)unitWithoutPostfix) + Offset.Value;
        }

        public Pressure<TOffsetOther> AsUnit<TOffsetOther>(PressureUnit<TOffsetOther> unit) where TOffsetOther : IPressureOffset, new()
        {
            var pressureInOtherOffset = new Pressure<TOffsetOther>(this);
            return pressureInOtherOffset.AsUnit(unit);
        }
    }
}