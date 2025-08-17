using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Erx.Verification.Infrastructure.DataTransferObjects
{
    public class SendInputResponse
    {
        [JsonPropertyName("result")]
        public bool IsSucceeded { get; set; }
        [JsonPropertyName("error")]
        public Error Error { get; set; }
    }

    public class Error
    {
        [JsonPropertyName("type")]
        public string Type { get; set; }
        [JsonPropertyName("code")]
        public string Code { get; set; }
        [JsonPropertyName("details")]
        public List<string> Details { get; set; }
    }
}
