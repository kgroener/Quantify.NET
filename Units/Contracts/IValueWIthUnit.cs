using Apocalibs.Units.Types.Metadata.Contracts;

namespace Apocalibs.Units.Contracts
{
    internal interface IValueWithUnit<TUnit, TMetadata> : IValueWithUnit
        where TUnit : IValueWithUnit<TUnit, TMetadata>
        where TMetadata : IUnitMetadata, new()
    {
        TUnit AsSI();
        TUnit AsUnit(string unit);
    }

    public interface IValueWithUnit
    {
        string Unit { get; }
        double Value { get; }
    }
}