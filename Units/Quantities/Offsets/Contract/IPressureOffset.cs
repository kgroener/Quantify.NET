namespace Apocalibs.Units.Quantities.Offsets.Contract
{
    public interface IPressureOffset
    {
        string FullName { get; }
        string Postfix { get; }
        Pressure Value { get; }
    }
}