using System.Text.Json.Serialization;

namespace Erx.Verification.Domain.ApexObjects
{
    public class CancelAllOrdersResponse
    {
        [JsonPropertyName("result")]
        public bool Result { get; set; }
        [JsonPropertyName("errormsg")]
        public string ErrorMsg { get; set; }
        [JsonPropertyName("errorcode")]
        public int ErrorCode { get; set; }
        [JsonPropertyName("detail")]
        public string Detail { get; set; }
    }
}
