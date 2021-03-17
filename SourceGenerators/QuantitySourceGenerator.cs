using Apocalibs.Units.SourceGenerators.SyntaxReceivers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;

namespace Apocalibs.Units.SourceGenerators
{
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

        private ##NAME##(double originalValue, ##UNIT_TYPE## originalUnit, double newValue, ##UNIT_TYPE## newUnit)
        {
            if (!QuantityConversionHelper.TryGetUnitDefinition((string)newUnit, Metadata, out _))
            {
                throw new ArgumentException($""Unknown {nameof(##TYPE##)} unit: {newUnit}"", nameof(newUnit));
            }

            _originalValue = originalValue;
            _originalUnit = (string)originalUnit;
            Value = newValue;
            Unit = (string)newUnit;
        }

        public ##NAME##(double value, ##UNIT_TYPE## unit) : this(value, unit, value, unit)
        {
        }

        internal static ##METADATA## Metadata => QuantityMetadataHelper.GetMetadata<##TYPE##, ##UNIT_TYPE##, ##METADATA##>();

        public string Unit { get; }
        public double Value { get; }

        public static implicit operator double(##TYPE## l)
        {
            return l.Value;
        }

        public static ##TYPE## operator -(##TYPE## a, ##TYPE## b)
        {
            return a.Subtract<##TYPE##, ##UNIT_TYPE##, ##METADATA##>(b, Metadata, (v, u) => new ##TYPE##(v, u));
        }

        public static ##TYPE## operator +(##TYPE## a, ##TYPE## b)
        {
            return a.Add<##TYPE##, ##UNIT_TYPE##, ##METADATA##>(b, Metadata, (v, u) => new ##TYPE##(v, u));
        }

        public static double operator ^(##TYPE## a, int b)
        {
            return Math.Pow(a.Value, b);
        }

        public ##TYPE## AsSI()
        {
            return AsUnit((##UNIT_TYPE##)Metadata.SI);
        }

        public ##TYPE## AsUnit(##UNIT_TYPE## unit)
        {
            return this.AsUnit<##TYPE##, ##UNIT_TYPE##, ##METADATA##>((string)unit, _originalValue, _originalUnit, Metadata,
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

        private static string GetFileName(INamedTypeSymbol metadataSymbol, string simpleQuantityName)
        {
            StringBuilder quantityFileNameBuilder = new StringBuilder();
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

            var quantityFileName = quantityFileNameBuilder.ToString();
            return quantityFileName;
        }

        private static string GetGenericTypeDefinitions(INamedTypeSymbol symbol)
        {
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
            if (symbol.IsGenericType)
            {
                return $"{quantityName}{GetGenericTypeDefinitions(symbol)}";
            }
            return quantityName;
        }

        private static string GetUnitPropertyName(string name)
        {
            var unitNameBuilder = new StringBuilder();

            var unitName = Regex.Replace(name, @"[\(\)-]", string.Empty);

            var parts = unitName.Split(' ');
            foreach (var part in parts)
            {
                if (string.IsNullOrWhiteSpace(part))
                {
                    continue;
                }

                var firstCharacter = char.ToUpper(part[0]);
                unitNameBuilder.Append(firstCharacter).Append(part.Substring(1));
            }

            return unitNameBuilder.ToString();
        }

        private void AddQuantityFromMetadata(GeneratorExecutionContext context, INamedTypeSymbol metadataSymbol, string simpleQuantityName, string quantityTypeName, string unitContainerTypeName)
        {
            var quantityFileName = GetFileName(metadataSymbol, simpleQuantityName);

            var quantityDefinition = GetQuantityDefinition(simpleQuantityName, metadataSymbol);

            Debug.WriteLine($"Adding {quantityFileName}.cs");

            var sourceCode = QuantitySourceCode
                .Replace("##DEFINITION##", quantityDefinition)
                .Replace("##TYPE##", quantityTypeName)
                .Replace("##UNIT_TYPE##", unitContainerTypeName)
                .Replace("##NAME##", simpleQuantityName)
                .Replace("##METADATA##", metadataSymbol.ToDisplayString());

            context.AddSource($"{quantityFileName}.cs", SourceText.From(sourceCode, Encoding.UTF8));
        }

        private void AddQuantityToQuantityContainer(StringBuilder quantityContainerBuilder, INamedTypeSymbol metadataSymbol, string simpleQuantityName, string quantityTypeName)
        {
            if (metadataSymbol.IsGenericType)
            {
                var genericTypeDefinition = GetGenericTypeDefinitions(metadataSymbol);
                StringBuilder genericQuantityGetterBuilder = new StringBuilder()
                    .AppendLine($"\t\tpublic {quantityTypeName} {simpleQuantityName}Of{genericTypeDefinition}()")
                    .AppendLine(GetTypeConstraints(metadataSymbol));
            }
            else
            {
                quantityContainerBuilder.Append($"\t\tpublic {quantityTypeName} {simpleQuantityName} ").AppendLine("{ get; set; }");
            }
        }

        private string AddUnitContainerFromMetadata(GeneratorExecutionContext context, INamedTypeSymbol metadataSymbol, string simpleQuantityName)
        {
            HashSet<string> usedPropertyNames = new HashSet<string>();

            var genericTypeDefinition = GetGenericTypeDefinitions(metadataSymbol);

            var unitContainerName = $"{simpleQuantityName}Unit";
            var unitContainerType = metadataSymbol.IsGenericType ? $"{unitContainerName}{genericTypeDefinition}" : unitContainerName;

            StringBuilder unitContainer = new StringBuilder()
                .AppendLine("namespace Apocalibs.Units.Quantities")
                .AppendLine("{")
                .AppendLine($"\tpublic readonly struct {unitContainerType}")
                .Append(GetTypeConstraints(metadataSymbol))
                .AppendLine("\t{")
                .AppendLine()
                .AppendLine($"\t\tinternal {unitContainerName}(string  unit)")
                .AppendLine("\t\t{")
                .AppendLine("\t\t\tUnit = unit;")
                .AppendLine("\t\t}")
                .AppendLine()
                .AppendLine("\t\tpublic string Unit { get; }")
                .AppendLine()
                .AppendLine($"\t\tpublic static implicit operator {unitContainerType}(string unit)")
                .AppendLine("\t\t{")
                .AppendLine($"\t\t\treturn new {unitContainerType}(unit);")
                .AppendLine("\t\t}")
                .AppendLine()
                .AppendLine($"\t\tpublic static explicit operator string({unitContainerType} unit)")
                .AppendLine("\t\t{")
                .AppendLine($"\t\t\treturn unit.Unit;")
                .AppendLine("\t\t}")
                .AppendLine()
                .AppendLine($"\t\tpublic override string ToString()")
                .AppendLine("\t\t{")
                .AppendLine($"\t\t\treturn Unit;")
                .AppendLine("\t\t}")
                .AppendLine();

            foreach (var attribute in metadataSymbol.GetAttributes())
            {
                if (attribute.AttributeClass.ToDisplayString() != "Apocalibs.Units.Attributes.UnitDefinitionAttribute")
                {
                    continue;
                }

                var abbreviation = attribute.ConstructorArguments[0].Value.ToString();
                var name = attribute.ConstructorArguments[1].Value.ToString();

                var unitPropertyName = GetUnitPropertyName(name);
                if (usedPropertyNames.Contains(unitPropertyName))
                {
                    Debug.WriteLine($"Skipped duplicate: {unitPropertyName}");
                    continue;
                }

                abbreviation = Regex.Replace(abbreviation, "[\"]", "\\\"");
                unitContainer.AppendLine($"\t\tpublic static {unitContainerName} {unitPropertyName} => \"{abbreviation}\";");
                usedPropertyNames.Add(unitPropertyName);
            }

            unitContainer
                .AppendLine("\t}")
                .AppendLine("}");

            var fileName = GetFileName(metadataSymbol, unitContainerName);

            context.AddSource($"{fileName}.cs", SourceText.From(unitContainer.ToString(), Encoding.UTF8));

            return unitContainerType;
        }

        private string GetQuantityDefinition(string quantityName, INamedTypeSymbol metadataSymbol)
        {
            var definitionBuilder = new StringBuilder();

            var quantityTypeName = GetQuantityTypeName(quantityName, metadataSymbol);

            definitionBuilder.Append($"public readonly partial struct {quantityTypeName}");
            definitionBuilder.AppendLine($" : IQuantity<{quantityTypeName}, ##UNIT_TYPE##, {metadataSymbol.ToDisplayString()}>");

            if (metadataSymbol.IsGenericType)
            {
                definitionBuilder.AppendLine(GetTypeConstraints(metadataSymbol));
            }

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
            if (!(context.SyntaxContextReceiver is QuantityMetadataSyntaxReceiver quantitySyntax))
            {
                return;
            }

            //if (!Debugger.IsAttached)
            //{
            //    Debugger.Launch();
            //}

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
                var simpleQuantityName = metadataSymbol.Name.Replace("Metadata", string.Empty);
                var quantityTypeName = GetQuantityTypeName(simpleQuantityName, metadataSymbol);

                var unitContainerTypeName = AddUnitContainerFromMetadata(context, metadataSymbol, simpleQuantityName);
                AddQuantityFromMetadata(context, metadataSymbol, simpleQuantityName, quantityTypeName, unitContainerTypeName);
                AddQuantityToQuantityContainer(quantityContainerBuilder, metadataSymbol, simpleQuantityName, quantityTypeName);
            }

            quantityContainerBuilder
                .AppendLine("\t}")
                .AppendLine("}");

            context.AddSource("QuantityContainer.cs", SourceText.From(quantityContainerBuilder.ToString(), Encoding.UTF8));
        }

        public void Initialize(GeneratorInitializationContext context)
        {
            context.RegisterForSyntaxNotifications(() => new QuantityMetadataSyntaxReceiver());
        }
    }
}