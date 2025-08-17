using System.Text.Json;

namespace Erx.Verification.Application.Interfaces
{
    public interface IJsonSerializer
    {
        string Serialize<T>(T value, JsonSerializerOptions options = null);
        T Deserialize<T>(string json, JsonSerializerOptions options = null);
        bool TryDeserialize<T>(string json, out T value, JsonSerializerOptions options = null);
    }
}
