using System.Text.Json.Serialization;

namespace Erx.Verification.Infrastructure.DataTransferObjects
{
    internal class LedRawResponse
    {
        [JsonPropertyName("isLedBlacklist")]
        public bool IsLedBlacklist { get; set; }
    }
}
