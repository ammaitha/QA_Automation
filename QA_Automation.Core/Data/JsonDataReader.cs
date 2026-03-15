using Newtonsoft.Json;

namespace QA_Automation.Core.Data
{
    public static class JsonDataReader
    {
        public static T? Read<T>(string relativePath) where T : class
        {
            var filePath = Path.Combine(AppContext.BaseDirectory, relativePath);
            if (!File.Exists(filePath))
            {
                return null;
            }

            var payload = File.ReadAllText(filePath);
            return JsonConvert.DeserializeObject<T>(payload);
        }
    }
}
