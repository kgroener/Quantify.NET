using System.Text;
using Quantify.NET.SourceGenerator.Models;

namespace Quantify.NET.SourceGenerator.Source
{
    internal class Sources
    {
        private const string QuantitySource = @"
#nullable enable

using Quantify.NET.Extensions;
using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Values;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace #{NAMESPACE}#
{
    public readonly partial struct #{QUANTITY_NAME}#
    {
        /// <summary>
        /// Creates a default instance of #{QUANTITY_NAME}#.
        /// </summary>
        [SetsRequiredMembers]
        public #{QUANTITY_NAME}#()
        {
            Value = default;
            Unit = #{QUANTITY_UNIT}#.SIBaseUnit;
        }

        /// <summary>
        /// Creates a new instance of #{QUANTITY_NAME}# with the given value and unit.
        /// </summary>
        [SetsRequiredMembers]
        public #{QUANTITY_NAME}#(#{QUANTITY_VALUE}# value, #{QUANTITY_UNIT}# unit)
        {
            Value = value;
            Unit = unit;
        }

        /// <inheritdoc />
        public required #{QUANTITY_VALUE}# Value { get; init; }

        /// <inheritdoc />
        public required #{QUANTITY_UNIT}# Unit { get; init; }

        /// <inheritdoc />
        string IQuantity<#{QUANTITY_VALUE}#>.Unit => Unit.Abbreviation;

        /// <inheritdoc />
        public static #{QUANTITY_NAME}# Create(#{QUANTITY_VALUE}# value, #{QUANTITY_UNIT}# unit)
        {
            return new #{QUANTITY_NAME}#(value, unit);
        }

        /// <inheritdoc />
        public #{QUANTITY_NAME}# ConvertTo(#{QUANTITY_UNIT}# unit)
        {
            return Create(Unit.Convert(Value, unit), unit);
        }

        /// <inheritdoc />
        public #{QUANTITY_NAME}# ConvertToBaseUnit()
        {
            return Create(Unit.Convert(Value, #{QUANTITY_UNIT}#.BaseUnit), #{QUANTITY_UNIT}#.BaseUnit);
        }

        /// <inheritdoc />
        public #{QUANTITY_NAME}# ConvertToSIUnit()
        {
            return Create(Unit.Convert(Value, #{QUANTITY_UNIT}#.SIBaseUnit), #{QUANTITY_UNIT}#.SIBaseUnit);
        }

        /// <inheritdoc />
        public int CompareTo(#{QUANTITY_NAME}# other)
        {
            var converted = other.ConvertTo(Unit);

            bool isAlmostEqual = Value.IsEqualWithinTolerance(converted.Value);
            return isAlmostEqual ? 0 : Value.CompareTo(converted.Value);
        }

        /// <inheritdoc />
        public bool IsSameAs(#{QUANTITY_NAME}# other)
        {
            return this.IsSameAs<#{QUANTITY_NAME}#, #{QUANTITY_VALUE}#, #{QUANTITY_UNIT}#, #{QUANTITY_DELTA}#, #{QUANTITY_DELTA_UNIT}#>(other);
        }

        /// <inheritdoc />
        public bool Equals(#{QUANTITY_NAME}# other)
        {
            return Value.IsEqualWithinTolerance(other.Value) && Unit.Equals(other.Unit);
        }

        /// <inheritdoc />
        public override bool Equals(object? obj)
        {
            if (obj is #{QUANTITY_NAME}# q)
            {
                return Equals(q);
            }

            return false;
        }

        /// <inheritdoc />
        public override int GetHashCode()
        {
            return HashCode.Combine(Value, Unit);
        }

        /// <inheritdoc />
        public override string ToString()
        {
            return this.ToString<#{QUANTITY_NAME}#, #{QUANTITY_VALUE}#, #{QUANTITY_UNIT}#, #{QUANTITY_DELTA}#, #{QUANTITY_DELTA_UNIT}#>(null, null);
        }

        /// <inheritdoc />
        public string ToString(string format)
        {
            return this.ToString<#{QUANTITY_NAME}#, #{QUANTITY_VALUE}#, #{QUANTITY_UNIT}#, #{QUANTITY_DELTA}#, #{QUANTITY_DELTA_UNIT}#>(format, null);
        }

        /// <inheritdoc />
        public string ToString(CultureInfo culture)
        {
            return this.ToString<#{QUANTITY_NAME}#, #{QUANTITY_VALUE}#, #{QUANTITY_UNIT}#, #{QUANTITY_DELTA}#, #{QUANTITY_DELTA_UNIT}#>(null, culture);
        }

        /// <inheritdoc />
        public string ToString(string format, CultureInfo culture)
        {
            return this.ToString<#{QUANTITY_NAME}#, #{QUANTITY_VALUE}#, #{QUANTITY_UNIT}#, #{QUANTITY_DELTA}#, #{QUANTITY_DELTA_UNIT}#>(format, culture);
        }

        /// <inheritdoc />
        public string ToString(string? format, IFormatProvider? formatProvider)
        {
            return this.ToString<#{QUANTITY_NAME}#, #{QUANTITY_VALUE}#, #{QUANTITY_UNIT}#, #{QUANTITY_DELTA}#, #{QUANTITY_DELTA_UNIT}#>(format, formatProvider);
        }

        /// <inheritdoc />
        public static #{QUANTITY_NAME}# Parse(string s)
        {
            return QuantityHelper.Parse<#{QUANTITY_NAME}#, #{QUANTITY_VALUE}#, #{QUANTITY_UNIT}#, #{QUANTITY_DELTA}#, #{QUANTITY_DELTA_UNIT}#>(s, null);
        }

        /// <inheritdoc />
        public static #{QUANTITY_NAME}# Parse(string s, CultureInfo culture)
        {
            return QuantityHelper.Parse<#{QUANTITY_NAME}#, #{QUANTITY_VALUE}#, #{QUANTITY_UNIT}#, #{QUANTITY_DELTA}#, #{QUANTITY_DELTA_UNIT}#>(s, culture);
        }

        /// <inheritdoc />
        public static #{QUANTITY_NAME}# Parse(string s, IFormatProvider? provider)
        {
            return QuantityHelper.Parse<#{QUANTITY_NAME}#, #{QUANTITY_VALUE}#, #{QUANTITY_UNIT}#, #{QUANTITY_DELTA}#, #{QUANTITY_DELTA_UNIT}#>(s, provider);
        }

        /// <inheritdoc />
        public static bool TryParse([NotNullWhen(true)] string? s, [MaybeNullWhen(false)] out #{QUANTITY_NAME}# result)
        {
            return QuantityHelper.TryParse<#{QUANTITY_NAME}#, #{QUANTITY_VALUE}#, #{QUANTITY_UNIT}#, #{QUANTITY_DELTA}#, #{QUANTITY_DELTA_UNIT}#>(s, null, out result);
        }

        /// <inheritdoc />
        public static bool TryParse([NotNullWhen(true)] string? s, CultureInfo culture, [MaybeNullWhen(false)] out #{QUANTITY_NAME}# result)
        {
            return QuantityHelper.TryParse<#{QUANTITY_NAME}#, #{QUANTITY_VALUE}#, #{QUANTITY_UNIT}#, #{QUANTITY_DELTA}#, #{QUANTITY_DELTA_UNIT}#>(s, culture, out result);
        }

        /// <inheritdoc />
        public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, [MaybeNullWhen(false)] out #{QUANTITY_NAME}# result)
        {
            return QuantityHelper.TryParse<#{QUANTITY_NAME}#, #{QUANTITY_VALUE}#, #{QUANTITY_UNIT}#, #{QUANTITY_DELTA}#, #{QUANTITY_DELTA_UNIT}#>(s, provider, out result);
        }

        /// <inheritdoc />
        public static bool operator ==(#{QUANTITY_NAME}# left, #{QUANTITY_NAME}# right)
        {
            return left.IsSameAs(right);
        }

        /// <inheritdoc />
        public static bool operator !=(#{QUANTITY_NAME}# left, #{QUANTITY_NAME}# right)
        {
            return !left.IsSameAs(right);
        }

        /// <inheritdoc />
        public static bool operator <(#{QUANTITY_NAME}# left, #{QUANTITY_NAME}# right)
        {
            return left.CompareTo(right) < 0;
        }

        /// <inheritdoc />
        public static bool operator >(#{QUANTITY_NAME}# left, #{QUANTITY_NAME}# right)
        {
            return left.CompareTo(right) > 0;
        }

        /// <inheritdoc />
        public static bool operator <=(#{QUANTITY_NAME}# left, #{QUANTITY_NAME}# right)
        {
            return left.CompareTo(right) <= 0;
        }

        /// <inheritdoc />
        public static bool operator >=(#{QUANTITY_NAME}# left, #{QUANTITY_NAME}# right)
        {
            return left.CompareTo(right) >= 0;
        }

        /// <inheritdoc />
        public static #{QUANTITY_NAME}# operator *(#{QUANTITY_NAME}# left, #{QUANTITY_VALUE}# right)
        {
            return new #{QUANTITY_NAME}#(left.Value * right, left.Unit);
        }

        /// <inheritdoc />
        public static #{QUANTITY_NAME}# operator /(#{QUANTITY_NAME}# left, #{QUANTITY_VALUE}# right)
        {
            return new #{QUANTITY_NAME}#(left.Value / right, left.Unit);
        }

        /// <inheritdoc />
        public static Ratio<#{QUANTITY_NAME}#, #{QUANTITY_VALUE}#> operator /(#{QUANTITY_NAME}# left, #{QUANTITY_NAME}# right)
        {
            return new Ratio<#{QUANTITY_NAME}#, #{QUANTITY_VALUE}#>(left.Value / right.ConvertTo(left.Unit).Value);
        }

        /// <inheritdoc />
        public static #{QUANTITY_NAME}# operator +(#{QUANTITY_NAME}# left, #{QUANTITY_DELTA}# right)
        {
            var delta = right.ConvertTo(left.Unit.AsDelta<#{QUANTITY_DELTA_UNIT}#>());

            return new #{QUANTITY_NAME}#(left.Value + delta.Value, left.Unit);
        }

        /// <inheritdoc />
        public static #{QUANTITY_NAME}# operator -(#{QUANTITY_NAME}# left, #{QUANTITY_DELTA}# right)
        {
            var delta = right.ConvertTo(left.Unit.AsDelta<#{QUANTITY_DELTA_UNIT}#>());

            return new #{QUANTITY_NAME}#(left.Value - delta.Value, left.Unit);
        }

        /// <inheritdoc />
        public static #{QUANTITY_NAME}# operator +(#{QUANTITY_NAME}# left, #{QUANTITY_VALUE}# right)
        {
            return new #{QUANTITY_NAME}#(left.Value + right, left.Unit);
        }

        /// <inheritdoc />
        public static #{QUANTITY_NAME}# operator -(#{QUANTITY_NAME}# left, #{QUANTITY_VALUE}# right)
        {
            return new #{QUANTITY_NAME}#(left.Value - right, left.Unit);
        }

        /// <inheritdoc />
        public static explicit operator #{QUANTITY_VALUE}#(#{QUANTITY_NAME}# self)
        {
            return self.Value;
        }
    }
}
";

        private const string QuantityFromUnitSource = @"
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using #{NAMESPACE}#;

namespace #{UNIT_NAMESPACE}#
{

    public partial record #{UNIT_NAME}# : ICreateQuantityFromUnit<#{QUANTITY_TYPE}#, #{QUANTITY_VALUE}#> 
    {
        /// <inheritdoc />
        public #{QUANTITY_TYPE}# WithValue(#{QUANTITY_VALUE}# value)
        {
            return new #{QUANTITY_TYPE}#(value, this);
        }
    }
}
";

        private const string ExplicitQuantityFromUnitSource = @"
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using #{NAMESPACE}#;

namespace #{UNIT_NAMESPACE}#
{

    public partial record #{UNIT_NAME}# : ICreateQuantityFromUnit<#{QUANTITY_TYPE}#, #{QUANTITY_VALUE}#> 
    {
        /// <inheritdoc />
        #{QUANTITY_TYPE}# ICreateQuantityFromUnit<#{QUANTITY_TYPE}#, #{QUANTITY_VALUE}#>.WithValue(#{QUANTITY_VALUE}# value)
        {
            return new #{QUANTITY_TYPE}#(value, this);
        }
    }
}
";

        private const string UnitSource = @"
#nullable enable

using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Contracts;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using static #{NAMESPACE}#.#{UNIT_NAME}#;

namespace #{NAMESPACE}#
{
    public partial record #{UNIT_NAME}# : 
        PrefixableUnit<#{UNIT_NAME}#, #{VALUE_TYPE}#, CompositeUnitBuilder, IPrefixable#{UNIT_NAME}#s<#{UNIT_NAME}#>>, 
        IUnitMetadata<#{UNIT_NAME}#>,
        IStatic#{UNIT_NAME}#s<#{UNIT_NAME}#>
    {
        private #{UNIT_NAME}#(string abbreviation, string name, #{VALUE_TYPE}# factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        private #{UNIT_NAME}#(string abbreviation, string name, Func<#{VALUE_TYPE}#, #{VALUE_TYPE}#> conversionToSI, Func<#{VALUE_TYPE}#, #{VALUE_TYPE}#> conversionFromSI) : base(abbreviation, name, conversionToSI, conversionFromSI)
        {
        }

        /// <inheritdoc />
        protected override #{UNIT_NAME}# Create(string abbreviation, string name, #{VALUE_TYPE}# factor, bool isPrefixAllowed)
        {
            return new #{UNIT_NAME}#(abbreviation, name, factor, isPrefixAllowed);
        }

        /// <inheritdoc />
        protected override #{UNIT_NAME}# Create(string abbreviation, string name, Func<#{VALUE_TYPE}#, #{VALUE_TYPE}#> conversionToSI, Func<#{VALUE_TYPE}#, #{VALUE_TYPE}#> conversionFromSI)
        {
            return new #{UNIT_NAME}#(abbreviation, name, conversionToSI, conversionFromSI);
        }

        /// <inheritdoc />
        static #{UNIT_NAME}#[] IUnitMetadata<#{UNIT_NAME}#>.GetUnits()
        {
            return [
                #{UNITS}#]; 
        }

        /// <summary>
        ///     Explicitly converts a string to a unit using invariant culture.
        /// </summary>
        /// <param name=""unit""></param>
        public static explicit operator #{UNIT_NAME}#(string unit)
        {
            return Parse(unit, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// The composite builder class for #{UNIT_NAME}#.
        /// </summary>
        public sealed class CompositeUnitBuilder :
            CompositeUnitBuilderExtended<CompositeUnitBuilder, None, #{UNIT_NAME}#>,
            ICompositeUnitBuilder<CompositeUnitBuilder, None, #{UNIT_NAME}#>,
            IPrefixedUnitBuilder<CompositeUnitBuilder, IPrefixable#{UNIT_NAME}#s<#{UNIT_NAME}#>>
        {
            private CompositeUnitBuilder(None precedingUnit) : base(precedingUnit)
            {
            }

            private CompositeUnitBuilder(MetricUnitPrefix prefix) : base(prefix)
            {
            }

            /// <inheritdoc />
            static IPrefixable#{UNIT_NAME}#s<#{UNIT_NAME}#> IPrefixedUnitBuilder<CompositeUnitBuilder, IPrefixable#{UNIT_NAME}#s<#{UNIT_NAME}#>>.Create(
                MetricUnitPrefix prefix)
            {
                return new CompositeUnitBuilder(prefix);
            }

            /// <inheritdoc />
            public static CompositeUnitBuilder Create(None precedingUnit)
            {
                return new CompositeUnitBuilder(precedingUnit);
            }

            /// <inheritdoc />
            public static implicit operator CompositeUnitBuilder(None unit)
            {
                return new CompositeUnitBuilder(unit);
            }
        }

        /// <summary>
        /// The composite builder class for #{UNIT_NAME}#.
        /// </summary>
        public sealed class CompositeUnitBuilder<TUnitIn, TCompositeUnit> : 
            CompositeUnitBuilderBase<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, TUnitIn, TCompositeUnit>,
            ICompositeUnit<None, TUnitIn>,
            ICompositeUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, TUnitIn, #{UNIT_NAME}#>,
            IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, IPrefixableBase#{UNIT_NAME}#s<TCompositeUnit>>
            where TCompositeUnit : ICompositeUnit<TUnitIn, #{UNIT_NAME}#>
        {
            private CompositeUnitBuilder(TUnitIn precedingUnit) : base(precedingUnit)
            {
            }

            private CompositeUnitBuilder(MetricUnitPrefix prefix) : base(prefix)
            {
            }

            /// <inheritdoc />
            static IPrefixableBase#{UNIT_NAME}#s<TCompositeUnit> IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, IPrefixableBase#{UNIT_NAME}#s<TCompositeUnit>>.Create(
                MetricUnitPrefix prefix)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(prefix);
            }

            /// <inheritdoc />
            public static CompositeUnitBuilder<TUnitIn, TCompositeUnit> Create(TUnitIn precedingUnit)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(precedingUnit);
            }

            /// <inheritdoc />
            public static implicit operator CompositeUnitBuilder<TUnitIn, TCompositeUnit>(TUnitIn unit)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(unit);
            }

            /// <inheritdoc />
            public static ICompositeUnit<None, TUnitIn> CreateFrom(None unit1, TUnitIn unit2)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(unit2);
            }

            /// <inheritdoc />
            bool ICompositeUnit<None, TUnitIn>.TryGetComponents([NotNullWhen(true)] out None? unit1, [NotNullWhen(true)] out TUnitIn? unit2)
            {
                throw new NotSupportedException();
            }
        }

        /// <summary>
        /// The composite builder class for #{UNIT_NAME}#.
        /// </summary>
        public sealed class CompositeUnitBuilder<TUnitIn1, TUnitIn2, TCompositeUnit> : 
            CompositeUnitBuilderBase<CompositeUnitBuilder<TUnitIn1, TUnitIn2, TCompositeUnit>, IntermediateComposedUnit<TUnitIn1, TUnitIn2>, TCompositeUnit>,
            ICompositeUnitBuilder<CompositeUnitBuilder<TUnitIn1, TUnitIn2, TCompositeUnit>, TUnitIn1, TUnitIn2, #{UNIT_NAME}#>,
            IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn1, TUnitIn2, TCompositeUnit>, IPrefixableBase#{UNIT_NAME}#s<TCompositeUnit>>
            where TCompositeUnit : ICompositeUnit<TUnitIn1, TUnitIn2, #{UNIT_NAME}#>
        {
            private CompositeUnitBuilder(IntermediateComposedUnit<TUnitIn1, TUnitIn2> precedingUnit) : base(precedingUnit)
            {
            }

            private CompositeUnitBuilder(MetricUnitPrefix prefix) : base(prefix)
            {
            }

            /// <inheritdoc />
            static IPrefixableBase#{UNIT_NAME}#s<TCompositeUnit> IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn1, TUnitIn2, TCompositeUnit>, IPrefixableBase#{UNIT_NAME}#s<TCompositeUnit>>.Create(
                MetricUnitPrefix prefix)
            {
                return new CompositeUnitBuilder<TUnitIn1, TUnitIn2, TCompositeUnit>(prefix);
            }

            /// <inheritdoc />
            public static CompositeUnitBuilder<TUnitIn1, TUnitIn2, TCompositeUnit> Create(IntermediateComposedUnit<TUnitIn1, TUnitIn2> precedingUnit)
            {
                return new CompositeUnitBuilder<TUnitIn1, TUnitIn2, TCompositeUnit>(precedingUnit);
            }

            /// <inheritdoc />
            public static implicit operator CompositeUnitBuilder<TUnitIn1, TUnitIn2, TCompositeUnit>(IntermediateComposedUnit<TUnitIn1, TUnitIn2> unit)
            {
                return new CompositeUnitBuilder<TUnitIn1, TUnitIn2, TCompositeUnit>(unit);
            }

            static ICompositeUnit<TUnitIn1, TUnitIn2> ICompositeUnit<TUnitIn1, TUnitIn2>.CreateFrom(TUnitIn1 unit1, TUnitIn2 unit2)
            {
                return Create((IntermediateComposedUnit<TUnitIn1, TUnitIn2>)IntermediateComposedUnit<TUnitIn1, TUnitIn2>.CreateFrom(unit1, unit2));
            }

            bool ICompositeUnit<TUnitIn1, TUnitIn2>.TryGetComponents([NotNullWhen(true)] out TUnitIn1? unit1, [NotNullWhen(true)] out TUnitIn2? unit2)
            {
                throw new NotSupportedException();
            }
        }

        /// <summary>
        ///     The composite builder class for #{UNIT_NAME}#.
        /// </summary>
        public sealed class CompositeUnitBuilder<TUnitIn1, TUnitIn2, TUnitIn3, TCompositeUnit> :
            CompositeUnitBuilderBase<CompositeUnitBuilder<TUnitIn1, TUnitIn2, TUnitIn3, TCompositeUnit>, IntermediateComposedUnit<TUnitIn1, TUnitIn2, TUnitIn3>, TCompositeUnit>,
            ICompositeUnitBuilder<CompositeUnitBuilder<TUnitIn1, TUnitIn2, TUnitIn3, TCompositeUnit>, TUnitIn1, TUnitIn2, TUnitIn3, #{UNIT_NAME}#>,
            IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn1, TUnitIn2, TUnitIn3, TCompositeUnit>, IPrefixableBase#{UNIT_NAME}#s<TCompositeUnit>>
            where TCompositeUnit : ICompositeUnit<TUnitIn1, TUnitIn2, TUnitIn3, #{UNIT_NAME}#>
        {
            private CompositeUnitBuilder(IntermediateComposedUnit<TUnitIn1, TUnitIn2, TUnitIn3> precedingUnit) : base(precedingUnit)
            {
            }

            private CompositeUnitBuilder(MetricUnitPrefix prefix) : base(prefix)
            {
            }

            /// <inheritdoc />
            public static CompositeUnitBuilder<TUnitIn1, TUnitIn2, TUnitIn3, TCompositeUnit> Create(IntermediateComposedUnit<TUnitIn1, TUnitIn2, TUnitIn3> unit1)
            {
                return new CompositeUnitBuilder<TUnitIn1, TUnitIn2, TUnitIn3, TCompositeUnit>(unit1);
            }

            /// <inheritdoc />
            public static implicit operator CompositeUnitBuilder<TUnitIn1, TUnitIn2, TUnitIn3, TCompositeUnit>(IntermediateComposedUnit<TUnitIn1, TUnitIn2, TUnitIn3> unit)
            {
                return new CompositeUnitBuilder<TUnitIn1, TUnitIn2, TUnitIn3, TCompositeUnit>(unit);
            }


            /// <inheritdoc />
            public static ICompositeUnit<IntermediateComposedUnit<TUnitIn1, TUnitIn2>, TUnitIn3> CreateFrom(IntermediateComposedUnit<TUnitIn1, TUnitIn2> unit1, TUnitIn3 unit2)
            {
                return new CompositeUnitBuilder<TUnitIn1, TUnitIn2, TUnitIn3, TCompositeUnit>(new IntermediateComposedUnit<TUnitIn1, TUnitIn2, TUnitIn3>(unit1.Unit1, unit1.Unit2, unit2));
            }

            /// <inheritdoc />
            public bool TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<TUnitIn1, TUnitIn2>? unit1, [NotNullWhen(true)] out TUnitIn3? unit2)
            {
                throw new NotSupportedException();
            }

            /// <inheritdoc />
            public static ICompositeUnit<TUnitIn1, TUnitIn2, TUnitIn3> CreateFrom(TUnitIn1 unit1, TUnitIn2 unit2, TUnitIn3 unit3)
            {
                return new CompositeUnitBuilder<TUnitIn1, TUnitIn2, TUnitIn3, TCompositeUnit>(new IntermediateComposedUnit<TUnitIn1, TUnitIn2, TUnitIn3>(unit1, unit2, unit3));
            }

            /// <inheritdoc />
            public bool TryGetComponents([NotNullWhen(true)] out TUnitIn1? unit1, [NotNullWhen(true)] out TUnitIn2? unit2, [NotNullWhen(true)] out TUnitIn3? unit3)
            {
                throw new NotSupportedException();
            }

            /// <inheritdoc />
            static IPrefixableBase#{UNIT_NAME}#s<TCompositeUnit>
                IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn1, TUnitIn2, TUnitIn3, TCompositeUnit>, IPrefixableBase#{UNIT_NAME}#s<TCompositeUnit>>.Create(MetricUnitPrefix prefix)
            {
                return new CompositeUnitBuilder<TUnitIn1, TUnitIn2, TUnitIn3, TCompositeUnit>(prefix);
            }
        }

        /// <summary>
        /// The composite builder class for #{UNIT_NAME}#.
        /// </summary>
        public abstract partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            CompositeUnitBuilderBase<TSelf, TUnitIn, TCompositeUnit>,
            I#{UNIT_NAME}#s<TCompositeUnit>
            where TCompositeUnit : ICompositeUnit<TUnitIn, #{UNIT_NAME}#>
            where TSelf : CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit>
        {
            /// <summary>
            /// Creates a new composite builder class for #{UNIT_NAME}# with a specified preceding unit.
            /// </summary>
            protected CompositeUnitBuilderExtended(TUnitIn precedingUnit) : base(precedingUnit)
            {
            }

            /// <summary>
            /// Creates a new composite builder class for #{UNIT_NAME}# with a specfied prefix.
            /// </summary>
            protected CompositeUnitBuilderExtended(MetricUnitPrefix prefix) : base(prefix)
            {
            }
        }

        /// <summary>
        /// The composite builder class for #{UNIT_NAME}#.
        /// </summary>
        public abstract class CompositeUnitBuilderBase<TSelf, TUnitIn, TCompositeUnit> :
            PrefixedCompositeUnitBuilder<IPrefixableBase#{UNIT_NAME}#s<TCompositeUnit>>,
            IBase#{UNIT_NAME}#s<TCompositeUnit>
            where TCompositeUnit : ICompositeUnit<TUnitIn, #{UNIT_NAME}#>
            where TSelf : CompositeUnitBuilderBase<TSelf, TUnitIn, TCompositeUnit>
        {
            /// <summary>
            /// The preceding unit of the composite unit.
            /// </summary>
            protected readonly TUnitIn _precedingUnit;

            /// <summary>
            /// The prefix of the composite unit.
            /// </summary>
            protected MetricUnitPrefix _prefix = MetricUnitPrefix.None;

            /// <summary>
            /// Creates a new composite builder class for #{UNIT_NAME}# with a specified preceding unit.
            /// </summary>
            protected CompositeUnitBuilderBase(TUnitIn precedingUnit)
            {
                _precedingUnit = precedingUnit;
            }

            /// <summary>
            /// Creates a new composite builder class for #{UNIT_NAME}# with a specfied prefix.
            /// </summary>
            protected CompositeUnitBuilderBase(MetricUnitPrefix prefix)
            {
                if (typeof(TUnitIn) != typeof(None))
                {
                    throw new InvalidOperationException(""Expected a None unit as preceding unit."");
                }

                _precedingUnit = default!;
                _prefix = prefix;
            }

            #{PREFIXABLE_UNIT_IMPLEMENTATIONS}#

            /// <inheritdoc />
            public override IPrefixableBase#{UNIT_NAME}#s<TCompositeUnit> Create(MetricUnitPrefix prefix)
            {
                _prefix = prefix;
                return this;
            }
        }

        /// <summary>
        /// Contains all base units of #{UNIT_NAME}#.
        /// </summary>
        public interface IBase#{UNIT_NAME}#s<out TCompositeUnit> : IPrefixableBase#{UNIT_NAME}#s<TCompositeUnit>
        {
            #{NON_PREFIXABLE_UNITS}#
        }

        /// <summary>
        /// Contains all base and extended units of #{UNIT_NAME}#.
        /// </summary>
        public partial interface I#{UNIT_NAME}#s<out TCompositeUnit> : IBase#{UNIT_NAME}#s<TCompositeUnit>, IPrefixable#{UNIT_NAME}#s<TCompositeUnit>
        {
            
        }

        /// <summary>
        /// Contains all base prefixable units of #{UNIT_NAME}#.
        /// </summary>
        public interface IPrefixableBase#{UNIT_NAME}#s<out TCompositeUnit>
        {
            #{PREFIXABLE_UNITS}#
        }

        /// <summary>
        /// Contains all base and extended prefixable units of #{UNIT_NAME}#.
        /// </summary>
        public partial interface IPrefixable#{UNIT_NAME}#s<out TCompositeUnit> : IPrefixableBase#{UNIT_NAME}#s<TCompositeUnit>
        {
            
        }

        /// <summary>
        /// Contains all base units of #{UNIT_NAME}# as static properties.
        /// </summary>
        public interface IStatic#{UNIT_NAME}#s<out TCompositeUnit>
        {
            #{COMPOSITE_UNIT_INTERFACES}#
        }
    }
}
";

        private const string QuantityMarkerAttribute = @"
#nullable enable

namespace Quantify.NET.Attributes
{
    [System.AttributeUsage(System.AttributeTargets.Class | System.AttributeTargets.Struct)]
    internal class GeneratedQuantityAttribute : System.Attribute
    {
    }
}
";

        private const string UnitMarkerAttribute = @"
#nullable enable

namespace Quantify.NET.Attributes
{
    [System.AttributeUsage(System.AttributeTargets.Class | System.AttributeTargets.Struct)]
    internal class GeneratedUnitAttribute : System.Attribute
    {
        public GeneratedUnitAttribute()
        {
            ValueType = typeof(double);
        }

        public System.Type ValueType { get; set; }
    }
}
";

        private const string PrefixableMarkerAttribute = @"
#nullable enable

namespace Quantify.NET.Attributes
{
    [System.AttributeUsage(System.AttributeTargets.Property)]
    internal class PrefixableAttribute : System.Attribute
    {
    }
}
";

        private const string NonCompositeUnitMarkerAttribute = @"
#nullable enable

namespace Quantify.NET.Attributes
{
    [System.AttributeUsage(System.AttributeTargets.Property)]
    internal class NonCompositeUnitAttribute : System.Attribute
    {
    }
}
";

        private const string UnitAliasAttribute = @"
#nullable enable

namespace Quantify.NET.Attributes
{
    [System.AttributeUsage(System.AttributeTargets.Property, AllowMultiple = true)]
    internal class UnitAliasAttribute : System.Attribute
    {
        public UnitAliasAttribute(string abbreviation, string? name = null)
        {
            Abbreviation = abbreviation;
            Name = name;
        }

        public string Abbreviation { get; }
        public string? Name { get; }
    }
}
";

        public static string GetQuantityAttributeSource()
        {
            return QuantityMarkerAttribute;
        }

        public static string GetUnitAttributeSource()
        {
            return UnitMarkerAttribute;
        }

        public static string GetPrefixableAttributeSource()
        {
            return PrefixableMarkerAttribute;
        }

        public static string GetUnitAliasAttributeSource()
        {
            return UnitAliasAttribute;
        }

        public static string GetNonCompositeUnitAttributeSource()
        {
            return NonCompositeUnitMarkerAttribute;
        }

        public static string GetQuantitySource(QuantityToGenerate quantity)
        {
            var builder = new StringBuilder(QuantitySource);
            var source = builder
                .Replace("#{NAMESPACE}#", quantity.Namespace!)
                .Replace("#{QUANTITY_NAME}#", quantity.Name!)
                .Replace("#{QUANTITY_VALUE}#", quantity.TValue!)
                .Replace("#{QUANTITY_UNIT}#", quantity.TUnit!)
                .Replace("#{QUANTITY_DELTA}#", quantity.TDelta!)
                .Replace("#{QUANTITY_DELTA_UNIT}#", quantity.TDeltaUnit!)
                .ToString();

            return source;
        }

        public static string GetUnitSource(UnitToGenerate unit)
        {
            var builder = new StringBuilder(UnitSource);

            var nonPrefixableUnitProperties = new StringBuilder();
            foreach (string u in unit.NonPrefixableUnits)
            {
                nonPrefixableUnitProperties.AppendLine("/// <summary>").Append("            ");
                nonPrefixableUnitProperties.AppendLine($"/// Continues composing a new unit using {u}").Append("            ");
                nonPrefixableUnitProperties.AppendLine("/// </summary>").Append("            ");
                nonPrefixableUnitProperties.AppendLine($"public TCompositeUnit {u} {{ get; }}").Append("            ");
            }

            var prefixableUnitProperties = new StringBuilder();
            foreach (var u in unit.PrefixableUnits)
            {
                prefixableUnitProperties.AppendLine("/// <summary>").Append("            ");
                prefixableUnitProperties.AppendLine($"/// Continues composing a new unit using {u}").Append("            ");
                prefixableUnitProperties.AppendLine("/// </summary>").Append("            ");
                prefixableUnitProperties.AppendLine($"public TCompositeUnit {u} {{ get; }}").Append("            ");
            }

            var prefixableUnitImplementations = new StringBuilder();
            var compositeUnitInterfaces = new StringBuilder();
            foreach (var u in unit.PrefixableUnits.Concat(unit.NonPrefixableUnits))
            {
                compositeUnitInterfaces.AppendLine("/// <summary>").Append("            ");
                compositeUnitInterfaces.AppendLine($"/// Starts composing a new unit using {u}").Append("            ");
                compositeUnitInterfaces.AppendLine("/// </summary>").Append("            ");
                compositeUnitInterfaces.AppendLine($"public static abstract TCompositeUnit {u} {{ get; }}").Append("            ");
                
                prefixableUnitImplementations.AppendLine("/// <inheritdoc/>").Append("            ");
                prefixableUnitImplementations.AppendLine($"public TCompositeUnit {u} => (TCompositeUnit)TCompositeUnit.CreateFrom(_precedingUnit, {unit.Name}.{u}.GetPrefixedUnit(_prefix));").Append("            ");
            }

            var unitsStringBuilder = new StringBuilder();

            foreach (var u in unit.PrefixableUnits.Concat(unit.NonPrefixableUnits).Concat(unit.NonCompositeUnits))
            {
                unitsStringBuilder.Append(u).Append(", ");
                foreach (var alias in unit.AliasUnits[u])
                {
                    string aliasName = alias.Name != null ? $"\"{alias.Name}\"" : "null";
                    unitsStringBuilder.Append($"{u}.GetAlias(\"{alias.Abbreviation}\", {aliasName})").Append(", ");
                }

                unitsStringBuilder.AppendLine().Append("                ");
            }

            var source = builder
                .Replace("#{NAMESPACE}#", unit.Namespace!)
                .Replace("#{UNIT_NAME}#", unit.Name!)
                .Replace("#{VALUE_TYPE}#", unit.ValueType)
                .Replace("#{NON_PREFIXABLE_UNITS}#", nonPrefixableUnitProperties.ToString())
                .Replace("#{PREFIXABLE_UNITS}#", prefixableUnitProperties.ToString())
                .Replace("#{COMPOSITE_UNIT_INTERFACES}#", compositeUnitInterfaces.ToString())
                .Replace("#{PREFIXABLE_UNIT_IMPLEMENTATIONS}#", prefixableUnitImplementations.ToString())
                .Replace("#{UNITS}#", unitsStringBuilder.ToString())
                .ToString();

            return source;
        }

        internal static string GetQuantityFromUnitSource(QuantityToGenerate quantity, bool isFirst)
        {
            var builder = isFirst ? new StringBuilder(QuantityFromUnitSource) : new StringBuilder(ExplicitQuantityFromUnitSource);

            var source = builder
                .Replace("#{NAMESPACE}#", quantity.Namespace!)
                .Replace("#{UNIT_NAMESPACE}#", quantity.UnitNamespace!)
                .Replace("#{UNIT_NAME}#", quantity.UnitName!)
                .Replace("#{QUANTITY_TYPE}#", quantity.TSelf!)
                .Replace("#{QUANTITY_VALUE}#", quantity.TValue!)
                .ToString();

            return source;
        }
    }
}
