using System;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Text.Json;
using System.Text.Json.Serialization;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Contracts;

namespace Quantify.NET.Serialization
{
    /// <summary>
    /// Determines how quantities are written to JSON.
    /// </summary>
    public enum QuantityJsonFormat
    {
        /// <summary>
        /// Writes quantities as an object, e.g. <c>{ "value": 5, "unit": "m" }</c>.
        /// </summary>
        Object,

        /// <summary>
        /// Writes quantities as a string, e.g. <c>"5 m"</c>.
        /// </summary>
        String,
    }

    /// <summary>
    /// A <see cref="JsonConverterFactory"/> for all quantities.
    /// Both <c>{ "value": 5, "unit": "m" }</c> and <c>"5 m"</c> are accepted when reading;
    /// <see cref="Format"/> determines what is written.
    /// </summary>
    /// <example>
    /// <code>
    /// var options = new JsonSerializerOptions().AddQuantifyConverters();
    /// var json = JsonSerializer.Serialize(Length.Of(5, LengthUnit.Meter), options); // {"value":5,"unit":"m"}
    /// </code>
    /// </example>
    public sealed class QuantityJsonConverterFactory : JsonConverterFactory
    {
        /// <summary>
        /// Creates a factory that writes quantities in the specified format.
        /// </summary>
        /// <param name="format">The output format.</param>
        public QuantityJsonConverterFactory(QuantityJsonFormat format = QuantityJsonFormat.Object)
        {
            Format = format;
        }

        /// <summary>
        /// The output format.
        /// </summary>
        public QuantityJsonFormat Format { get; }

        /// <inheritdoc />
        public override bool CanConvert(Type typeToConvert)
        {
            return GetQuantityInterface(typeToConvert) is not null;
        }

        /// <inheritdoc />
        public override JsonConverter? CreateConverter(Type typeToConvert, JsonSerializerOptions options)
        {
            var arguments = GetQuantityInterface(typeToConvert)!.GetGenericArguments();
            var converterType = typeof(QuantityJsonConverter<,,,,>).MakeGenericType(arguments);
            return (JsonConverter?)Activator.CreateInstance(converterType, Format);
        }

        private static Type? GetQuantityInterface(Type type)
        {
            return type.IsValueType
                ? type.GetInterfaces().FirstOrDefault(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IQuantity<,,,,>) && i.GetGenericArguments()[0] == type)
                : null;
        }
    }

    /// <summary>
    /// A JSON converter for a specific quantity.
    /// </summary>
    public sealed class QuantityJsonConverter<TSelf, TValue, TUnit, TDelta, TDeltaUnit> : JsonConverter<TSelf>
        where TSelf : struct, IQuantity<TSelf, TValue, TUnit, TDelta, TDeltaUnit>
        where TDelta : struct, IQuantity<TDelta, TValue, TDeltaUnit>
        where TUnit : Unit<TUnit, TValue>, IUnitMetadata<TUnit>
        where TValue : struct, IFloatingPoint<TValue>
        where TDeltaUnit : Unit<TDeltaUnit, TValue>, IUnitMetadata<TDeltaUnit>
    {
        private readonly QuantityJsonFormat _format;

        /// <summary>
        /// Creates a converter that writes quantities in the specified format.
        /// </summary>
        /// <param name="format">The output format.</param>
        public QuantityJsonConverter(QuantityJsonFormat format)
        {
            _format = format;
        }

        /// <inheritdoc />
        public override TSelf Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.String)
            {
                var s = reader.GetString()!;
                return TSelf.TryParse(s, CultureInfo.InvariantCulture, out var parsed)
                    ? parsed
                    : throw new JsonException($"'{s}' is not a valid {typeof(TSelf).Name}.");
            }

            if (reader.TokenType != JsonTokenType.StartObject)
            {
                throw new JsonException($"Expected a string or object for {typeof(TSelf).Name}.");
            }

            TValue? value = null;
            TUnit? unit = null;

            while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
            {
                if (reader.TokenType != JsonTokenType.PropertyName)
                {
                    throw new JsonException();
                }

                var name = reader.GetString();
                reader.Read();

                if (string.Equals(name, "value", StringComparison.OrdinalIgnoreCase))
                {
                    value = JsonSerializer.Deserialize<TValue>(ref reader, options);
                }
                else if (string.Equals(name, "unit", StringComparison.OrdinalIgnoreCase))
                {
                    var unitString = reader.GetString();
                    if (!Unit<TUnit, TValue>.TryParse(unitString, CultureInfo.InvariantCulture, out unit))
                    {
                        throw new JsonException($"'{unitString}' is not a valid {typeof(TUnit).Name}.");
                    }
                }
                else
                {
                    reader.Skip();
                }
            }

            if (value is null || unit is null)
            {
                throw new JsonException($"A {typeof(TSelf).Name} requires both 'value' and 'unit'.");
            }

            return TSelf.Of(value.Value, unit);
        }

        /// <inheritdoc />
        public override void Write(Utf8JsonWriter writer, TSelf quantity, JsonSerializerOptions options)
        {
            if (_format == QuantityJsonFormat.String)
            {
                writer.WriteStringValue(quantity.ToString(null, CultureInfo.InvariantCulture));
                return;
            }

            writer.WriteStartObject();
            writer.WritePropertyName("value");
            JsonSerializer.Serialize(writer, quantity.Value, options);
            writer.WriteString("unit", quantity.Unit.Abbreviation);
            writer.WriteEndObject();
        }
    }

    /// <summary>
    /// A <see cref="JsonConverterFactory"/> that writes units as their abbreviation, e.g. <c>"m/s"</c>.
    /// </summary>
    public sealed class UnitJsonConverterFactory : JsonConverterFactory
    {
        /// <inheritdoc />
        public override bool CanConvert(Type typeToConvert)
        {
            return GetUnitBase(typeToConvert) is not null;
        }

        /// <inheritdoc />
        public override JsonConverter? CreateConverter(Type typeToConvert, JsonSerializerOptions options)
        {
            var arguments = GetUnitBase(typeToConvert)!.GetGenericArguments();
            return (JsonConverter?)Activator.CreateInstance(typeof(UnitJsonConverter<,>).MakeGenericType(arguments));
        }

        private static Type? GetUnitBase(Type? type)
        {
            for (; type is not null; type = type.BaseType)
            {
                if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Unit<,>))
                {
                    return type;
                }
            }

            return null;
        }
    }

    /// <summary>
    /// A JSON converter for a specific unit, using its abbreviation.
    /// </summary>
    public sealed class UnitJsonConverter<TUnit, TValue> : JsonConverter<TUnit>
        where TUnit : Unit<TUnit, TValue>, IUnitMetadata<TUnit>
        where TValue : struct, IFloatingPoint<TValue>
    {
        /// <inheritdoc />
        public override TUnit Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var s = reader.GetString();
            return Unit<TUnit, TValue>.TryParse(s, CultureInfo.InvariantCulture, out var unit)
                ? unit
                : throw new JsonException($"'{s}' is not a valid {typeof(TUnit).Name}.");
        }

        /// <inheritdoc />
        public override void Write(Utf8JsonWriter writer, TUnit value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.Abbreviation);
        }
    }

    /// <summary>
    /// Extension methods to register the Quantify.NET JSON converters.
    /// </summary>
    public static class JsonSerializerOptionsExtensions
    {
        /// <summary>
        /// Adds the quantity and unit converters to the options.
        /// </summary>
        /// <param name="options">The options to configure.</param>
        /// <param name="format">The format used to write quantities.</param>
        /// <returns>The same options instance.</returns>
        public static JsonSerializerOptions AddQuantifyConverters(this JsonSerializerOptions options, QuantityJsonFormat format = QuantityJsonFormat.Object)
        {
            options.Converters.Add(new QuantityJsonConverterFactory(format));
            options.Converters.Add(new UnitJsonConverterFactory());
            return options;
        }
    }
}
