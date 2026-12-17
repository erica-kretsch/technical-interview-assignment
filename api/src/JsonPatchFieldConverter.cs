using System.Text.Json;
using System.Text.Json.Serialization;

namespace TaskManager.Api;

public class JsonPatchFieldConverter : JsonConverterFactory
{
    public override bool CanConvert(Type typeToConvert)
        => typeToConvert.IsGenericType && typeToConvert.GetGenericTypeDefinition() == typeof(PatchField<>);
    public override JsonConverter? CreateConverter(Type typeToConvert, JsonSerializerOptions options)
    {
        var valueType = typeToConvert.GetGenericArguments()[0];
        var converterType = typeof(JsonPatchFieldConverterInner<>).MakeGenericType(valueType);
        return (JsonConverter?)Activator.CreateInstance(converterType);
    }
    private class JsonPatchFieldConverterInner<T> : JsonConverter<PatchField<T>>
    {
        public override PatchField<T> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null)
                return new PatchField<T>();
            var value = JsonSerializer.Deserialize<T>(ref reader, options);
            return new PatchField<T>(value!);
        }
        public override void Write(Utf8JsonWriter writer, PatchField<T> value, JsonSerializerOptions options)
        {
            if (!value.IsSet)
                writer.WriteNullValue();
            else
                JsonSerializer.Serialize(writer, value.Value, options);
        }
    }
}
