using Microsoft.Extensions.ObjectPool;
using System.Text.Json;
using WebAppLogin.Models;
using WebAppLogin.Services;

namespace WebAppLogin.Services
{
    public class SessionManagerService : ISessionManagerService
    {
        public void Add(string key, object obj, HttpContext context)
        {
            string chaine = JsonSerializer.Serialize(obj);
            context.Session.SetString(key, chaine);

        }
        public T? Get<T>(string key, HttpContext context)
        {

            //return JsonSerializer.Deserialize<T>(context.Session.GetString(key));
            try
            {
                var jsonString = context?.Session?.GetString(key);
                return string.IsNullOrEmpty(jsonString)
                    ? default
                    : JsonSerializer.Deserialize<T>(jsonString);
            }
            catch
            {
                return default;
            }
        }

    }
}
