using Apocalibs.Units.Types.Mechanics.Pressures;

namespace Apocalibs.Units.Types.Metadata.Mechanics.Pressures.Offsets.Contract
{
    public interface IPressureOffset
    {
        string FullName { get; }
        string Postfix { get; }
        Pressure Value { get; }
    }
}