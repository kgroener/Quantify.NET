using System;
using System.Diagnostics.CodeAnalysis;

namespace Quantify.NET.Quantities.Units.Base.Composition.Contracts
{
    public class IntermediateComposedUnit<TUnit1, TUnit2> : ICompositeUnit<TUnit1, TUnit2>
    {
        private IntermediateComposedUnit(TUnit1 unit1, TUnit2 unit2)
        {
            Unit1 = unit1;
            Unit2 = unit2;
        }

        public TUnit2 Unit2 { get; }

        public TUnit1 Unit1 { get; }

        /// <inheritdoc />
        public static ICompositeUnit<TUnit1, TUnit2> Create(TUnit1 unit1, TUnit2 unit2)
        {
            return new IntermediateComposedUnit<TUnit1, TUnit2>(unit1, unit2);
        }

        public bool TryGetComponents([NotNullWhen(true)] out TUnit1 unit1, [NotNullWhen(true)] out TUnit2 unit2)
        {
            unit1 = Unit1!;
            unit2 = Unit2!;
            return true;
        }
    }
}
