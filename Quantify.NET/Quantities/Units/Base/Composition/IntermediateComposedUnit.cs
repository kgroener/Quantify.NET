using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;

namespace Quantify.NET.Quantities.Units.Base.Composition
{
    /// <summary>
    /// Represents an intermediate unit being composed of two other units.
    /// </summary>
    /// <typeparam name="TUnit1"></typeparam>
    /// <typeparam name="TUnit2"></typeparam>
    public class IntermediateComposedUnit<TUnit1, TUnit2> : ICompositeUnit<TUnit1, TUnit2>
    {
        internal IntermediateComposedUnit(TUnit1 unit1, TUnit2 unit2)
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

    /// <summary>
    /// Represents an intermediate unit being composed of two other units.
    /// </summary>
    /// <typeparam name="TUnit1"></typeparam>
    /// <typeparam name="TUnit2"></typeparam>
    /// <typeparam name="TUnit3"></typeparam>
    public class IntermediateComposedUnit<TUnit1, TUnit2, TUnit3> : ICompositeUnit<TUnit1, TUnit2, TUnit3>
    {
        internal IntermediateComposedUnit(TUnit1 unit1, TUnit2 unit2, TUnit3 unit3)
        {
            Unit1 = unit1;
            Unit2 = unit2;
            Unit3 = unit3;
        }

        /// <summary>
        /// The first unit.
        /// </summary>
        public TUnit1 Unit1 { get; }

        /// <summary>
        /// The second unit.
        /// </summary>
        public TUnit2 Unit2 { get; }

        /// <summary>
        /// The third unit.
        /// </summary>
        public TUnit3 Unit3 { get; }

        /// <inheritdoc />
        public static ICompositeUnit<TUnit1, TUnit2, TUnit3> CreateFrom(TUnit1 unit1, TUnit2 unit2, TUnit3 unit3)
        {
            return new IntermediateComposedUnit<TUnit1, TUnit2, TUnit3>(unit1, unit2, unit3);
        }

        /// <inheritdoc />
        public static ICompositeUnit<IntermediateComposedUnit<TUnit1, TUnit2>, TUnit3> CreateFrom(IntermediateComposedUnit<TUnit1, TUnit2> unit1, TUnit3 unit2)
        {
            return new IntermediateComposedUnit<TUnit1, TUnit2, TUnit3>(unit1.Unit1, unit1.Unit2, unit2);
        }

        /// <summary>
        /// Tries to get the components of the composed unit.
        /// </summary>
        /// <param name="unit1"></param>
        /// <param name="unit2"></param>
        /// <param name="unit3"></param>
        /// <returns></returns>
        public bool TryGetComponents([NotNullWhen(true)] out TUnit1 unit1, [NotNullWhen(true)] out TUnit2 unit2, [NotNullWhen(true)] out TUnit3 unit3)
        {
            unit1 = Unit1!;
            unit2 = Unit2!;
            unit3 = Unit3!;
            return true;
        }

        /// <summary>
        /// Tries to get the components of the composed unit.
        /// </summary>
        /// <param name="unit1"></param>
        /// <param name="unit2"></param>
        /// <returns></returns>
        public bool TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<TUnit1, TUnit2>? unit1, [NotNullWhen(true)] out TUnit3? unit2)
        {
            unit1 = (IntermediateComposedUnit<TUnit1, TUnit2>)IntermediateComposedUnit<TUnit1, TUnit2>.CreateFrom(Unit1, Unit2);
            unit2 = Unit3!;
            return true;
        }
    }
}
