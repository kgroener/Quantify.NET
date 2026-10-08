using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Diagnostics.CodeAnalysis;
using System;

namespace Quantify.NET.Quantities.Units.Base.Composition
{
    /// <summary>
    /// An intermediate builder for creating a composite unit that is a ratio of two units.
    /// This is not a complete unit yet: continue the chain with <see cref="Per"/> followed by the denominator unit.
    /// </summary>
    /// <remarks>
    /// Example: <c>ThermalResistanceUnit.Kelvin.Per.Watt</c> produces a complete <c>ThermalResistanceUnit</c> (K.W⁻¹).
    /// </remarks>
    /// <typeparam name="TUnit1">The unit type of the numerator.</typeparam>
    /// <typeparam name="TUnit2">The unit type of the denominator.</typeparam>
    /// <typeparam name="TUnit2Builder">The builder used to select the denominator unit after <see cref="Per"/>.</typeparam>
    public class PerCompositeBuilder<TUnit1, TUnit2, TUnit2Builder> : ICompositeUnit<None, TUnit1>,
        ICompositeUnitBuilder<PerCompositeBuilder<TUnit1, TUnit2, TUnit2Builder>, TUnit1, TUnit2>
        where TUnit2Builder : ICompositeUnitBuilder<TUnit2Builder, TUnit1, TUnit2>
    {
        private PerCompositeBuilder(TUnit1 unit)
        {
            Per = TUnit2Builder.Create(unit);
        }

        /// <summary>
        /// Indicates the previous unit is divided by the next unit.
        /// Select the denominator unit on the returned builder to complete the composite unit.
        /// </summary>
        public TUnit2Builder Per { get; }

        /// <summary>
        /// Implicitly converts a unit to a builder.
        /// </summary>
        /// <param name="unit"></param>
        public static implicit operator PerCompositeBuilder<TUnit1, TUnit2, TUnit2Builder>(TUnit1 unit)
        {
            return new PerCompositeBuilder<TUnit1, TUnit2, TUnit2Builder>(unit);
        }

        /// <inheritdoc />
        public static ICompositeUnit<None, TUnit1> CreateFrom(None none, TUnit1 unit1)
        {
            return new PerCompositeBuilder<TUnit1, TUnit2, TUnit2Builder>(unit1);
        }

        bool ICompositeUnit<None, TUnit1>.TryGetComponents([NotNullWhen(true)] out None? unit1, [NotNullWhen(true)] out TUnit1? unit2)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Creates a new instance of <see cref="PerCompositeBuilder{TUnit1, TUnit2, TUnit2Builder}"/> from the given unit.
        /// </summary>
        /// <param name="unit1"></param>
        /// <returns></returns>
        public static PerCompositeBuilder<TUnit1, TUnit2, TUnit2Builder> Create(TUnit1 unit1)
        {
            return new PerCompositeBuilder<TUnit1, TUnit2, TUnit2Builder>(unit1);
        }
    }

    /// <summary>
    /// An intermediate builder for creating a composite unit that is a ratio of a two-unit product and a third unit.
    /// This is not a complete unit yet: continue the chain with <see cref="Per"/> followed by the denominator unit.
    /// </summary>
    /// <typeparam name="TUnit1">The first unit type of the numerator.</typeparam>
    /// <typeparam name="TUnit2">The second unit type of the numerator.</typeparam>
    /// <typeparam name="TUnit3">The unit type of the denominator.</typeparam>
    /// <typeparam name="TUnitBuilder">The builder used to select the denominator unit after <see cref="Per"/>.</typeparam>
    public class PerCompositeBuilder<TUnit1, TUnit2, TUnit3, TUnitBuilder> : ICompositeUnit<TUnit1, TUnit2>,
        ICompositeUnitBuilder<PerCompositeBuilder<TUnit1, TUnit2, TUnit3, TUnitBuilder>, IntermediateComposedUnit<TUnit1, TUnit2>, TUnit3>
        where TUnitBuilder : ICompositeUnitBuilder<TUnitBuilder, IntermediateComposedUnit<TUnit1, TUnit2>, TUnit3>
    {
        private PerCompositeBuilder(IntermediateComposedUnit<TUnit1, TUnit2> unit)
        {
            Per = TUnitBuilder.Create(unit);
        }

        /// <summary>
        /// Indicates the previous unit is divided by the next unit.
        /// Select the denominator unit on the returned builder to complete the composite unit.
        /// </summary>
        public TUnitBuilder Per { get; }

        /// <summary>
        /// Implicitly converts a unit to a builder.
        /// </summary>
        /// <param name="unit"></param>
        public static implicit operator PerCompositeBuilder<TUnit1, TUnit2, TUnit3, TUnitBuilder>(IntermediateComposedUnit<TUnit1, TUnit2> unit)
        {
            return new PerCompositeBuilder<TUnit1, TUnit2, TUnit3, TUnitBuilder>(unit);
        }

        /// <inheritdoc />
        public static ICompositeUnit<TUnit1, TUnit2> CreateFrom(TUnit1 unit1, TUnit2 unit2)
        {
            return new PerCompositeBuilder<TUnit1, TUnit2, TUnit3, TUnitBuilder>(
                (IntermediateComposedUnit<TUnit1, TUnit2>)IntermediateComposedUnit<TUnit1, TUnit2>.CreateFrom(unit1, unit2));
        }

        bool ICompositeUnit<TUnit1, TUnit2>.TryGetComponents([NotNullWhen(true)] out TUnit1? unit1, [NotNullWhen(true)] out TUnit2? unit2)
        {
            throw new NotSupportedException();
        }

        static PerCompositeBuilder<TUnit1, TUnit2, TUnit3, TUnitBuilder> ICompositeUnitBuilder<PerCompositeBuilder<TUnit1, TUnit2, TUnit3, TUnitBuilder>, IntermediateComposedUnit<TUnit1, TUnit2>, TUnit3>.Create(IntermediateComposedUnit<TUnit1, TUnit2> unit1)
        {
            return new PerCompositeBuilder<TUnit1, TUnit2, TUnit3, TUnitBuilder>(unit1);
        }
    }

    /// <summary>
    /// An intermediate builder for creating a composite unit that is a ratio of a three-unit product and a fourth unit.
    /// This is not a complete unit yet: continue the chain with <see cref="Per"/> followed by the denominator unit.
    /// </summary>
    /// <typeparam name="TUnit1">The first unit type of the numerator.</typeparam>
    /// <typeparam name="TUnit2">The second unit type of the numerator.</typeparam>
    /// <typeparam name="TUnit3">The third unit type of the numerator.</typeparam>
    /// <typeparam name="TUnit4">The unit type of the denominator.</typeparam>
    /// <typeparam name="TUnitBuilder">The builder used to select the denominator unit after <see cref="Per"/>.</typeparam>
    public class PerCompositeBuilder<TUnit1, TUnit2, TUnit3, TUnit4, TUnitBuilder> : ICompositeUnit<TUnit1, TUnit2, TUnit3>,
        ICompositeUnitBuilder<PerCompositeBuilder<TUnit1, TUnit2, TUnit3, TUnit4, TUnitBuilder>, IntermediateComposedUnit<TUnit1, TUnit2, TUnit3>, TUnit4>
        where TUnitBuilder : 
            ICompositeUnitBuilder<TUnitBuilder, IntermediateComposedUnit<TUnit1, TUnit2, TUnit3>, TUnit4>
    {
        private PerCompositeBuilder(IntermediateComposedUnit<TUnit1, TUnit2, TUnit3> unit)
        {
            Per = TUnitBuilder.Create(unit);
        }

        /// <summary>
        /// Indicates the previous unit is divided by the next unit.
        /// Select the denominator unit on the returned builder to complete the composite unit.
        /// </summary>
        public TUnitBuilder Per { get; }

        /// <inheritdoc />
        public static PerCompositeBuilder<TUnit1, TUnit2, TUnit3, TUnit4, TUnitBuilder> Create(IntermediateComposedUnit<TUnit1, TUnit2, TUnit3> unit1)
        {
            return new PerCompositeBuilder<TUnit1, TUnit2, TUnit3, TUnit4, TUnitBuilder>(unit1);
        }

        /// <inheritdoc/>
        public static ICompositeUnit<TUnit1, TUnit2, TUnit3> CreateFrom(TUnit1 unit1, TUnit2 unit2, TUnit3 unit3)
        {
            return new PerCompositeBuilder<TUnit1, TUnit2, TUnit3, TUnit4, TUnitBuilder>(
                (IntermediateComposedUnit<TUnit1, TUnit2, TUnit3>)IntermediateComposedUnit<TUnit1, TUnit2, TUnit3>.CreateFrom(unit1, unit2, unit3));
        }

        /// <inheritdoc/>
        public static ICompositeUnit<IntermediateComposedUnit<TUnit1, TUnit2>, TUnit3> CreateFrom(IntermediateComposedUnit<TUnit1, TUnit2> unit1, TUnit3 unit2)
        {
            return CreateFrom(unit1.Unit1, unit1.Unit2, unit2);
        }

        bool ICompositeUnit<TUnit1, TUnit2, TUnit3>.TryGetComponents([NotNullWhen(true)] out TUnit1? unit1, [NotNullWhen(true)] out TUnit2? unit2, [NotNullWhen(true)] out TUnit3? unit3)
        {
            throw new NotSupportedException(); 
        }

        bool ICompositeUnit<IntermediateComposedUnit<TUnit1, TUnit2>, TUnit3>.TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<TUnit1, TUnit2>? unit1, [NotNullWhen(true)] out TUnit3? unit2)
        {
            throw new NotSupportedException(); 
        }

        /// <inheritdoc />
        public static implicit operator PerCompositeBuilder<TUnit1, TUnit2, TUnit3, TUnit4, TUnitBuilder>(IntermediateComposedUnit<TUnit1, TUnit2, TUnit3> unit)
        {
            return new PerCompositeBuilder<TUnit1, TUnit2, TUnit3, TUnit4, TUnitBuilder>(unit);
        }
    }
}
