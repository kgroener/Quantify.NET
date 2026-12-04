using System.Text.Json;
using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Serialization;

namespace Quantify.NET.Tests.Serialization
{
    public class JsonConverterTests
    {
        private record Measurement(Length Distance, Length? Optional, LengthUnit Unit);

        [Test]
        public void Object_Format_RoundTrips()
        {
            var options = new JsonSerializerOptions().AddQuantifyConverters();
            var length = Length.Of(5, LengthUnit.Meter);

            var json = JsonSerializer.Serialize(length, options);

            Assert.That(json, Is.EqualTo("{\"value\":5,\"unit\":\"m\"}"));
            Assert.That(JsonSerializer.Deserialize<Length>(json, options), Is.EqualTo(length));
        }

        [Test]
        public void String_Format_RoundTrips()
        {
            var options = new JsonSerializerOptions().AddQuantifyConverters(QuantityJsonFormat.String);
            var length = Length.Of(5, LengthUnit.Kilo.Meter);

            var json = JsonSerializer.Serialize(length, options);

            Assert.That(json, Is.EqualTo("\"5 km\""));
            Assert.That(JsonSerializer.Deserialize<Length>(json, options), Is.EqualTo(length));
        }

        [TestCase("\"5 m\"")]
        [TestCase("{\"value\":5,\"unit\":\"m\"}")]
        [TestCase("{\"Unit\":\"m\",\"Value\":5,\"extra\":true}")]
        public void Read_AcceptsBothForms(string json)
        {
            var options = new JsonSerializerOptions().AddQuantifyConverters();

            Assert.That(JsonSerializer.Deserialize<Length>(json, options), Is.EqualTo(Length.Of(5, LengthUnit.Meter)));
        }

        [Test]
        public void Read_AsciiCompositeUnit()
        {
            var options = new JsonSerializerOptions().AddQuantifyConverters();

            var result = JsonSerializer.Deserialize<Acceleration>("{\"value\":9.81,\"unit\":\"m/s^2\"}", options);

            Assert.That(result, Is.EqualTo(Acceleration.Of(9.81, AccelerationUnit.Meter.Per.Second.Squared)));
        }

        [TestCase("\"5 bogus\"")]
        [TestCase("{\"value\":5}")]
        [TestCase("{\"value\":5,\"unit\":\"bogus\"}")]
        [TestCase("5")]
        public void Read_Invalid_Throws(string json)
        {
            var options = new JsonSerializerOptions().AddQuantifyConverters();

            Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<Length>(json, options));
        }

        [Test]
        public void Nested_RoundTrips()
        {
            var options = new JsonSerializerOptions().AddQuantifyConverters();
            var measurement = new Measurement(Length.Of(2, LengthUnit.Meter), null, LengthUnit.Kilo.Meter);

            var json = JsonSerializer.Serialize(measurement, options);
            var result = JsonSerializer.Deserialize<Measurement>(json, options);

            Assert.That(json, Does.Contain("\"Unit\":\"km\""));
            Assert.That(result, Is.EqualTo(measurement));
        }
    }
}
