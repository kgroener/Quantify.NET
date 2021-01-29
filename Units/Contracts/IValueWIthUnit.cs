namespace Apocalibs.Units.Contracts
{
    internal interface IValueWithUnit<TMetadata> : IValueWithUnit
        where TMetadata : IUnitMetadata, new()
    {
    }

    public interface IValueWithUnit
    {
        string Unit { get; }
        double Value { get; }
    }
}