using Erx.Verification.Application.Interfaces;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace Erx.Verification.Infrastructure.Services
{
    internal class JsonSerializer : IJsonSerializer
    {
        private readonly JsonSerializerOptions _options;

        public JsonSerializer(IOptions<JsonSerializerOptions> options)
        {
            _options = options.Value;
        }

        public string Serialize<T>(T value, JsonSerializerOptions options = null)
        {
            var json = System.Text.Json.JsonSerializer.Serialize(value, options ?? _options);
            return json;
        }

        public T Deserialize<T>(string json, JsonSerializerOptions options = null)
        {
            var obj = System.Text.Json.JsonSerializer.Deserialize<T>(json, options ?? _options);
            return obj;
        }

        public bool TryDeserialize<T>(string json, out T value, JsonSerializerOptions options = null)
        {
            value = System.Text.Json.JsonSerializer.Deserialize<T>(json, options ?? _options);
            return value is not null;
        }
    }
}
