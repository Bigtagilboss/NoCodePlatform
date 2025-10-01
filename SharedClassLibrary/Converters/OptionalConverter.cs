using Newtonsoft.Json;
using SharedClassLibrary.OptionalModels;

namespace SharedClassLibrary.Converters
{

    public class OptionalConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {
            return objectType.IsGenericType && objectType.GetGenericTypeDefinition() == typeof(Optional<>);
        }

        public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer)
        {
            var optionalType = value?.GetType();
            var valueProperty = optionalType?.GetProperty(nameof(Optional<object>.Value));
            var hasValueProperty = optionalType?.GetProperty(nameof(Optional<object>.HasValue));

            var hasValue = (bool?)hasValueProperty?.GetValue(value);
            if (hasValue == true)
            {
                var actualValue = valueProperty?.GetValue(value);
                serializer.Serialize(writer, actualValue);
            }
            else
            {
                writer.WriteNull();
            }
        }

        public override object? ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer)
        {
            var genericType = objectType.GetGenericArguments()[0];
            var optionalType = typeof(Optional<>).MakeGenericType(genericType);

            if (reader.TokenType == JsonToken.Null)
            {
                return Activator.CreateInstance(objectType, [null]);
            }

            try
            {
                var value = serializer.Deserialize(reader, genericType);
                return Activator.CreateInstance(optionalType, value);
            }
            catch (Exception ex)
            {
                throw new JsonSerializationException($"Error converting value {reader.Value} to type '{objectType}'.", ex);
            }
        }
    }

}