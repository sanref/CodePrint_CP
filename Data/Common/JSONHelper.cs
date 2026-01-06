using Newtonsoft.Json;
using System.IO;

namespace Volartec.Framework.Data.Common
{
    public static class JsonHelper
    {
        public static string Serialize<T>(T entity) where T : class
        {
            return JsonConvert.SerializeObject(entity);
        }
        public static T Deserialize<T>(string json) where T : class
        {
            return JsonConvert.DeserializeObject<T>(json);
        }
        public static string LoadJson(string filePath)
        {
            try
            {
                using (StreamReader r = new StreamReader(filePath))
                {
                    return r.ReadToEnd();
                }
            }
            catch 
            {
                return string.Empty;            
            }
        }
    }
}