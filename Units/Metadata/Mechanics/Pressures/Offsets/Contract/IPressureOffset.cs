using Apocalibs.Units.Quantities;

namespace Apocalibs.Units.Metadata.Mechanics.Pressures.Offsets.Contract
{
    public interface IPressureOffset
    {
        string FullName { get; }
        string Postfix { get; }
        Pressure Value { get; }
    }
}