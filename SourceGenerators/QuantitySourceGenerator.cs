using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;

namespace Apocalibs.Units.SourceGenerators
{
    internal class QuantitySyntaxReceiver : ISyntaxContextReceiver
    {
        private readonly List<INamedTypeSymbol> _classes = new List<INamedTypeSymbol>();
        public IEnumerable<INamedTypeSymbol> Classes => _classes;

        public void OnVisitSyntaxNode(GeneratorSyntaxContext context)
        {
            if (!(context.Node is ClassDeclarationSyntax classDeclarationSyntax))
            {
                return;
            }

            //#if DEBUG_SOURCE_GENERATOR
            //            if (!Debugger.IsAttached)
            //            {
            //                Debugger.Launch();
            //            }
            //#endif

            var classSymbol = context.SemanticModel.GetDeclaredSymbol(classDeclarationSyntax) as INamedTypeSymbol;

            if (!classSymbol.IsAbstract && classSymbol.AllInterfaces.Any(i => i.ToDisplayString() == "Apocalibs.Units.Metadata.Contracts.IQuantityMetadata"))
            {
                _classes.Add(classSymbol);
            }
        }
    }

    [Generator]
    public class QuantitySourceGenerator : ISourceGenerator
    {
        private const string QuantitySourceCode = @"
using Apocalibs.Units.Contracts;
using Apocalibs.Units.Helpers;
using System;
using System.Linq;

namespace Apocalibs.Units.Quantities
{
    ##DEFINITION##
    {
        private readonly string _originalUnit;
        private readonly double _originalValue;

        private ##NAME##(double originalValue, string originalUnit, double newValue, string newUnit)
        {
            if (!QuantityConversionHelper.TryGetUnitDefinition(newUnit, Metadata, out _))
            {
                throw new ArgumentException($""Unknown {nameof(##TYPE##)} unit: {newUnit}"", nameof(newUnit));
            }

            _originalValue = originalValue;
            _originalUnit = originalUnit;
            Value = newValue;
            Unit = newUnit;
        }

        public ##NAME##(double value, string unit) : this(value, unit, value, unit)
        {
        }

        internal static ##METADATA## Metadata => QuantityMetadataHelper.GetMetadata<##TYPE##, ##METADATA##>();
        public static string[] Units => Metadata.Units.Keys.ToArray();
        public string Unit { get; }
        public double Value { get; }

        public static implicit operator double(##TYPE## l)
        {
            return l.Value;
        }

        public static ##TYPE## operator -(##TYPE## a, ##TYPE## b)
        {
            return a.Subtract(b, Metadata, (v, u) => new ##TYPE##(v, u));
        }

        public static ##TYPE## operator +(##TYPE## a, ##TYPE## b)
        {
            return a.Add(b, Metadata, (v, u) => new ##TYPE##(v, u));
        }

        public static double operator ^(##TYPE## a, int b)
        {
            return Math.Pow(a.Value, b);
        }

        public ##TYPE## AsSI()
        {
            return AsUnit(Metadata.SI);
        }

        public ##TYPE## AsUnit(string unit)
        {
            return this.AsUnit<##TYPE##, ##METADATA##>(unit, _originalValue, _originalUnit, Metadata,
                (ov, ou, nv, nu) => new ##TYPE##(ov, ou, nv, nu));
        }

        public int CompareTo(##TYPE## other)
        {
            if (Unit == other.Unit)
            {
                return Value.CompareTo(other.Value);
            }

            return Value.CompareTo(other.AsUnit(Unit));
        }

        public int CompareTo(object obj)
        {
            if (!(obj is ##TYPE## other))
            {
                return 1;
            }

            return CompareTo(other);
        }

        public bool Equals(##TYPE## other)
        {
            if (Unit == other.Unit)
            {
                return Value.Equals(other.Value);
            }

            return Value.AreAlmostEqual(other.AsUnit(Unit));
        }

        public override string ToString()
        {
            return ToString(null, null);
        }

        public string ToString(string format)
        {
            return ToString(format, null);
        }

        public string ToString(IFormatProvider formatProvider)
        {
            return ToString(null, formatProvider);
        }

        public string ToString(string format, IFormatProvider formatProvider)
        {
            return this.ToString(Metadata, format, formatProvider);
        }
    }
}
";

        private static string GetGenericTypeDefinitions(INamedTypeSymbol symbol)
        {
            if (!symbol.IsGenericType)
            {
                return string.Empty;
            }

            var definitionBuilder = new StringBuilder();

            definitionBuilder.Append("<");
            bool addComma = false;
            foreach (var typeParameter in symbol.TypeParameters)
            {
                if (addComma)
                {
                    definitionBuilder.Append(",");
                }

                definitionBuilder.Append(typeParameter.Name);
                addComma = true;
            }
            definitionBuilder.Append(">");

            return definitionBuilder.ToString();
        }

        private static string GetQuantityTypeName(string quantityName, INamedTypeSymbol symbol)
        {
            return $"{quantityName}{GetGenericTypeDefinitions(symbol)}";
        }

        private string GetQuantityDefinition(string quantityName, INamedTypeSymbol metadataSymbol)
        {
            var definitionBuilder = new StringBuilder();

            var quantityTypeName = GetQuantityTypeName(quantityName, metadataSymbol);

            definitionBuilder.Append($"public readonly partial struct {quantityTypeName}");
            definitionBuilder.AppendLine($" : IQuantity<{quantityTypeName}, {metadataSymbol.ToDisplayString()}>");
            definitionBuilder.AppendLine(GetTypeConstraints(metadataSymbol));

            return definitionBuilder.ToString();
        }

        private string GetTypeConstraints(INamedTypeSymbol metadataSymbol)
        {
            StringBuilder definitionBuilder = new StringBuilder();
            foreach (var typeParameter in metadataSymbol.TypeParameters)
            {
                if (HasTypeConstraints(typeParameter))
                {
                    definitionBuilder.Append($"\t\twhere {typeParameter.Name} :");
                    var constraints = new List<string>();

                    if (typeParameter.HasValueTypeConstraint)
                    {
                        constraints.Add("struct");
                    }

                    if (typeParameter.HasReferenceTypeConstraint)
                    {
                        constraints.Add("class");
                    }

                    if (typeParameter.HasUnmanagedTypeConstraint)
                    {
                        constraints.Add("unmanaged");
                    }

                    if (typeParameter.HasNotNullConstraint)
                    {
                        constraints.Add("notnull");
                    }

                    foreach (var typeConstraint in typeParameter.ConstraintTypes)
                    {
                        constraints.Add($" {typeConstraint.ToDisplayString()}");
                    }

                    if (typeParameter.HasConstructorConstraint)
                    {
                        constraints.Add("new()");
                    }

                    definitionBuilder.AppendLine(string.Join(", ", constraints));
                }
            }

            return definitionBuilder.ToString();
        }

        private bool HasTypeConstraints(ITypeParameterSymbol typeParameterSymbol)
        {
            return
                typeParameterSymbol.HasReferenceTypeConstraint ||
                typeParameterSymbol.HasValueTypeConstraint ||
                typeParameterSymbol.HasConstructorConstraint ||
                typeParameterSymbol.HasNotNullConstraint ||
                typeParameterSymbol.HasUnmanagedTypeConstraint ||
                !typeParameterSymbol.ConstraintTypes.IsEmpty;
        }

        public void Execute(GeneratorExecutionContext context)
        {
            if (!(context.SyntaxContextReceiver is QuantitySyntaxReceiver quantitySyntax))
            {
                return;
            }

            StringBuilder quantityContainerBuilder = new StringBuilder();
            quantityContainerBuilder
                .AppendLine("using Apocalibs.Units.Quantities;")
                .AppendLine()
                .AppendLine("namespace Apocalibs.Units.Metadata.Models")
                .AppendLine("{")
                .AppendLine("\tinternal class QuantityContainer")
                .AppendLine("\t{");

            foreach (var metadataSymbol in quantitySyntax.Classes)
            {
                StringBuilder quantityFileNameBuilder = new StringBuilder();

                var simpleQuantityName = metadataSymbol.Name.Replace("Metadata", string.Empty);

                quantityFileNameBuilder.Append(simpleQuantityName);

                if (metadataSymbol.IsGenericType)
                {
                    quantityFileNameBuilder.Append("_Of");
                    foreach (var typeParameter in metadataSymbol.TypeParameters)
                    {
                        quantityFileNameBuilder.Append("_");
                        quantityFileNameBuilder.Append(typeParameter.Name);
                    }
                }

                var quantityDefinition = GetQuantityDefinition(simpleQuantityName, metadataSymbol);
                var quantityTypeName = GetQuantityTypeName(simpleQuantityName, metadataSymbol);
                var quantityFileName = quantityFileNameBuilder.ToString();

                if (metadataSymbol.IsGenericType)
                {
                    quantityContainerBuilder
                        .AppendLine($"\t\tpublic {quantityTypeName} {simpleQuantityName}Of{GetGenericTypeDefinitions(metadataSymbol)}()")
                        .Append(GetTypeConstraints(metadataSymbol))
                        .AppendLine($"\t\t\t => default({quantityTypeName});")
                        .AppendLine();
                }
                else
                {
                    quantityContainerBuilder
                        .Append($"\t\tpublic {quantityTypeName} {simpleQuantityName} ").AppendLine("{ get; set; }")
                        .AppendLine();
                }

               

                Debug.WriteLine($"Adding {quantityFileName}.cs");

                var sourceCode = QuantitySourceCode
                    .Replace("##TYPE##", quantityTypeName)
                    .Replace("##NAME##", simpleQuantityName)
                    .Replace("##METADATA##", metadataSymbol.ToDisplayString())
                    .Replace("##DEFINITION##", quantityDefinition);

                context.AddSource($"{quantityFileName}.cs", SourceText.From(sourceCode, Encoding.UTF8));
            }

            quantityContainerBuilder
                .AppendLine("\t}")
                .AppendLine("}");

            context.AddSource("QuantityContainer.cs", SourceText.From(quantityContainerBuilder.ToString(), Encoding.UTF8));
        }

        public void Initialize(GeneratorInitializationContext context)
        {
            context.RegisterForSyntaxNotifications(() => new QuantitySyntaxReceiver());
        }
    }
}