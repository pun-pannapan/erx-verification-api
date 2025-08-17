using System.Text.Json.Serialization;

namespace Erx.Verification.Infrastructure.DataTransferObjects
{
    public class MatiTokenResponse
    {
        [JsonPropertyName("access_token")]
        public string AccessToken { get; set; }
        [JsonPropertyName("expiresIn")]
        public int ExpiresIn { get; set; }
        [JsonPropertyName("payload")]
        public Payload Payload { get; set; }
    }

    public class Payload
    {
        [JsonPropertyName("user")]
        public User User { get; set; }
    }

    public class User
    {
        [JsonPropertyName("_id")]
        public string Id { get; set; }
    }
}
