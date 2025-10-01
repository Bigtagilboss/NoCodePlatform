using Newtonsoft.Json;
using SharedClassLibrary.Converters;

namespace SharedClassLibrary.OptionalModels
{

    [JsonConverter(typeof(OptionalConverter))]
    public struct Optional<T>(T value)
    {

        private T _value = value;
        private bool _isSet = true;

        public T Value
        {
            readonly get => _isSet ? _value : throw new InvalidOperationException("Value is not set");
            set
            {
                _value = value;
                _isSet = true;
            }
        }

        public readonly bool HasValue => _isSet;

    }

}