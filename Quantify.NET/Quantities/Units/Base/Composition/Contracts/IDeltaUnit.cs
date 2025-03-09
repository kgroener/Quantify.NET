using Quantify.NET.Quantities.Units.Base.Contracts;

namespace Quantify.NET.Quantities.Units.Base.Composition.Contracts
{
    public interface IDeltaUnit<out TSelf, in TUnit>
        where TSelf : IUnit<TSelf>, IUnitMetadata<TSelf>
        where TUnit : IUnit<TUnit>, IUnitMetadata<TUnit>
    {
        public static abstract TSelf CreateFrom(TUnit unit);
    }
}
