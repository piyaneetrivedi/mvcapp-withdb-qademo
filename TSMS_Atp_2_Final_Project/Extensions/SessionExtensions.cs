using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Http;

namespace TSMS_Atp_2_Final_Project.Extensions
{
    /// <summary>
    /// ISession stores only strings and bytes; entity objects the old application kept in
    /// Session[...] are stored as JSON under the same keys.
    /// </summary>
    public static class SessionExtensions
    {
        private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
        {
            ReferenceHandler = ReferenceHandler.IgnoreCycles
        };

        public static void SetObject<T>(this ISession session, string key, T value)
        {
            session.SetString(key, JsonSerializer.Serialize(value, Options));
        }

        public static T GetObject<T>(this ISession session, string key) where T : class
        {
            string json = session.GetString(key);
            return json == null ? null : JsonSerializer.Deserialize<T>(json, Options);
        }
    }
}
