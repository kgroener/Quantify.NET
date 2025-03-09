using System.Diagnostics.CodeAnalysis;

namespace Quantify.NET.Quantities.Units.Base.Composition.Contracts
{
    /// <summary>
    /// Represents an intermediate unit being composed of two other units.
    /// </summary>
    /// <typeparam name="TUnit1"></typeparam>
    /// <typeparam name="TUnit2"></typeparam>
    public class IntermediateComposedUnit<TUnit1, TUnit2> : ICompositeUnit<TUnit1, TUnit2>
    {
        private IntermediateComposedUnit(TUnit1 unit1, TUnit2 unit2)
        {
            Unit1 = unit1;
            Unit2 = unit2;
        }

        /// <summary>
        /// The first unit.
        /// </summary>
        public TUnit2 Unit2 { get; }

        /// <summary>
        /// The second unit.
        /// </summary>
        public TUnit1 Unit1 { get; }

        /// <inheritdoc />
        public static ICompositeUnit<TUnit1, TUnit2> CreateFrom(TUnit1 unit1, TUnit2 unit2)
        {
            return new IntermediateComposedUnit<TUnit1, TUnit2>(unit1, unit2);
        }

        /// <summary>
        /// Tries to get the components of the composed unit.
        /// </summary>
        /// <param name="unit1"></param>
        /// <param name="unit2"></param>
        /// <returns></returns>
        public bool TryGetComponents([NotNullWhen(true)] out TUnit1 unit1, [NotNullWhen(true)] out TUnit2 unit2)
        {
            unit1 = Unit1!;
            unit2 = Unit2!;
            return true;
        }
    }
}
