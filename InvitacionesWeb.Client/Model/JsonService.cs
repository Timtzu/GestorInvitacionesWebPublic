using System.Text.Json;


namespace InvitacionesWeb.Client.Model
{
   
    public class JsonService
    {
        private readonly JsonSerializerOptions _options;

        public JsonService()
        {
            _options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        }

        public T Deserialize<T>(string jsonString)
        {
            return JsonSerializer.Deserialize<T>(jsonString, _options);
        }

        public string Serialize<T>(T obj)
        {
            return JsonSerializer.Serialize(obj, _options);
        }
    }

}
