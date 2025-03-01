using Quantify.NET.Quantities.Units.Base.Contracts;

namespace Quantify.NET.Quantities.Units.Base.Composition.Contracts
{
    public interface ICompositeUnitBuilder<out TSelf, in TUnit1, TUnit2>
        where TSelf : ICompositeUnitBuilder<TSelf, TUnit1, TUnit2>
    {
        public static abstract TSelf Create(TUnit1 unit1);

        public static abstract implicit operator TSelf(TUnit1 unit);

    }
}
