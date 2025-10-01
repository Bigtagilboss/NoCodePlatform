using SharedClassLibrary.OptionalModels;

namespace SharedClassLibrary.Helpers
{

    public static class OptionalHelper
    {

        public static Dictionary<string, object> GetOptionalObject(object instance)
        {
            var properties = instance.GetType().GetProperties()
                .Where(p => p.PropertyType.IsGenericType &&
                           p.PropertyType.GetGenericTypeDefinition() == typeof(Optional<>));

            var result = new Dictionary<string, object>();

            foreach (var property in properties)
            {
                var optionalValue = (dynamic?)property.GetValue(instance);
                if (optionalValue?.HasValue == true)
                {
                    result[property.Name] = optionalValue.Value;
                }
            }

            return result;
        }

    }

}