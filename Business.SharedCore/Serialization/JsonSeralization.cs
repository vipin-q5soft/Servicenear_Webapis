using Newtonsoft.Json;

namespace Business.Shared.Serialization
{
    public class JsonSeralization
    {

        public static T DeSeralize<T>(string json)
        {
            if (string.IsNullOrEmpty(json)) return default(T);
            return JsonConvert.DeserializeObject<T>(json);
        }

        public static string Seralize(object input)
        {
            return JsonConvert.SerializeObject(input);
        }

    }
}
