using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using System.Diagnostics;
using System.Diagnostics.SymbolStore;
using System.Text;

namespace Quantify.NET.SourceGenerator
{
    [Generator(LanguageNames.CSharp)]
    public class QuantityGenerator : IIncrementalGenerator
    {
        private const string MarkerAttribute = @"
namespace Quantify.NET.Attributes
{
    [System.AttributeUsage(System.AttributeTargets.Class | System.AttributeTargets.Struct)]
    public class GeneratedQuantityAttribute : System.Attribute
    {
    }
}
";

        private const string QuantitySource = @"
#nullable enable

using Quantify.NET.Extensions;
using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Quantities.Base.Contracts;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace #{NAMESPACE}#
{
    public readonly partial struct #{QUANTITY_NAME}#
    {
        public #{QUANTITY_NAME}#()
        {
            Unit = #{QUANTITY_UNIT}#.SIBaseUnit;
        }

        public #{QUANTITY_NAME}#(#{QUANTITY_VALUE}# value, #{QUANTITY_UNIT}# unit)
        {
            Value = value;
            Unit = unit;
        }

        /// <inheritdoc />
        public #{QUANTITY_VALUE}# Value { get; }

        /// <inheritdoc />
        public #{QUANTITY_UNIT}# Unit { get; }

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
            return this.IsSameAs<#{QUANTITY_NAME}#, #{QUANTITY_VALUE}#, #{QUANTITY_UNIT}#>(other);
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
        public string ToString(string format)
        {
            return this.ToString<#{QUANTITY_NAME}#, #{QUANTITY_VALUE}#, #{QUANTITY_UNIT}#>(format, null);
        }

        /// <inheritdoc />
        public string ToString(CultureInfo culture)
        {
            return this.ToString<#{QUANTITY_NAME}#, #{QUANTITY_VALUE}#, #{QUANTITY_UNIT}#>(null, culture);
        }

        /// <inheritdoc />
        public string ToString(string format, CultureInfo culture)
        {
            return this.ToString<#{QUANTITY_NAME}#, #{QUANTITY_VALUE}#, #{QUANTITY_UNIT}#>(format, culture);
        }

        /// <inheritdoc />
        public string ToString(string? format, IFormatProvider? formatProvider)
        {
            return this.ToString<#{QUANTITY_NAME}#, #{QUANTITY_VALUE}#, #{QUANTITY_UNIT}#>(format, formatProvider);
        }

        /// <inheritdoc />
        public static #{QUANTITY_NAME}# Parse(string s)
        {
            return QuantityHelper.Parse<#{QUANTITY_NAME}#, #{QUANTITY_VALUE}#, #{QUANTITY_UNIT}#>(s, null);
        }

        /// <inheritdoc />
        public static #{QUANTITY_NAME}# Parse(string s, CultureInfo culture)
        {
            return QuantityHelper.Parse<#{QUANTITY_NAME}#, #{QUANTITY_VALUE}#, #{QUANTITY_UNIT}#>(s, culture);
        }

        /// <inheritdoc />
        public static #{QUANTITY_NAME}# Parse(string s, IFormatProvider? provider)
        {
            return QuantityHelper.Parse<#{QUANTITY_NAME}#, #{QUANTITY_VALUE}#, #{QUANTITY_UNIT}#>(s, provider);
        }

        /// <inheritdoc />
        public static bool TryParse([NotNullWhen(true)] string? s, [MaybeNullWhen(false)] out #{QUANTITY_NAME}# result)
        {
            return QuantityHelper.TryParse<#{QUANTITY_NAME}#, #{QUANTITY_VALUE}#, #{QUANTITY_UNIT}#>(s, null, out result);
        }

        /// <inheritdoc />
        public static bool TryParse([NotNullWhen(true)] string? s, CultureInfo culture, [MaybeNullWhen(false)] out #{QUANTITY_NAME}# result)
        {
            return QuantityHelper.TryParse<#{QUANTITY_NAME}#, #{QUANTITY_VALUE}#, #{QUANTITY_UNIT}#>(s, culture, out result);
        }

        /// <inheritdoc />
        public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, [MaybeNullWhen(false)] out #{QUANTITY_NAME}# result)
        {
            return QuantityHelper.TryParse<#{QUANTITY_NAME}#, #{QUANTITY_VALUE}#, #{QUANTITY_UNIT}#>(s, provider, out result);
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
    }
}
";

        public void Initialize(IncrementalGeneratorInitializationContext context)
        {
#if DEBUG_SOURCE_GENERATOR
            if (!Debugger.IsAttached)
            {
                Debugger.Launch();
            }
#endif 
            context.RegisterPostInitializationOutput(ctx => ctx.AddSource(
           "QuantityAttribute.g.cs",
           SourceText.From(MarkerAttribute, Encoding.UTF8)));

            var quantitiesToGenerate = context.SyntaxProvider.
                ForAttributeWithMetadataName(
                    "Quantify.NET.Attributes.GeneratedQuantityAttribute",
                    predicate: static (s, _) => true,
                    transform: static (ctx, _) => GetQuantityToGenerate(ctx.SemanticModel, ctx.TargetNode))
                .Where(static m => m is not null);

            context.RegisterSourceOutput(quantitiesToGenerate, static (spc, source) => Execute(source, spc));
        }

        private static void Execute(QuantityToGenerate? quantity, SourceProductionContext spc)
        {
            if (quantity == null)
            {
                return;
            }

            var source = QuantitySource
                .Replace("#{NAMESPACE}#", quantity.Namespace)
                .Replace("#{QUANTITY_NAME}#", quantity.Name)
                .Replace("#{QUANTITY_VALUE}#", quantity.TValue)
                .Replace("#{QUANTITY_UNIT}#", quantity.TUnit);

            spc.AddSource($"{quantity.Name}.g.cs", SourceText.From(source, Encoding.UTF8));
        }

        private static QuantityToGenerate? GetQuantityToGenerate(SemanticModel semanticModel, SyntaxNode targetNode)
        {
#if DEBUG_SOURCE_GENERATOR
            if (!Debugger.IsAttached)
            {
                Debugger.Launch();
            }
#endif 

            if (semanticModel.GetDeclaredSymbol(targetNode) is not INamedTypeSymbol symbol)
            {
                return null;
            }

            var interfaceSymbols = symbol.AllInterfaces.Where(i => i.ConstructedFrom.HasFullyQualifiedMetadataName("Quantify.NET.Quantities.Base.Contracts.IQuantity`3")).ToArray();

            if (interfaceSymbols.Length != 1)
            {
                return null;
            }

            var interfaceSymbol = interfaceSymbols[0];
            var typeArguments = interfaceSymbol.TypeArguments;
            var name = symbol.Name;
            var namespaceValue = symbol.GetFullNamespace();

            return new QuantityToGenerate()
            {
                Name = name,
                Namespace = namespaceValue,
                TSelf = typeArguments[0].GetFullyQualifiedMetadataName(),
                TValue = typeArguments[1].GetFullyQualifiedMetadataName(),
                TUnit = typeArguments[2].GetFullyQualifiedMetadataName()
            };

        }

        private class QuantityToGenerate
        {
            public string? Name { get; internal set; }
            public string? Namespace { get; internal set; }
            public string? TSelf { get; internal set; }
            public string? TValue { get; internal set; }
            public string? TUnit { get; internal set; }
        }
    }
}
