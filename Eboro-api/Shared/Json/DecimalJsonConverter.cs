using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Eboro_api.Shared.Json
{
    public class DecimalJsonConverter : JsonConverter<decimal>
    {
        private readonly string _format;

        public DecimalJsonConverter(int decimals)
        {
            _format = "F" + decimals;
        }

        public override decimal Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            // default read
            return reader.GetDecimal();
        }

        public override void Write(Utf8JsonWriter writer, decimal value, JsonSerializerOptions options)
        {
            var s = value.ToString(_format, CultureInfo.InvariantCulture);
            // Write as raw number with the desired formatting
            writer.WriteRawValue(s, skipInputValidation: true);
        }
    }
}
