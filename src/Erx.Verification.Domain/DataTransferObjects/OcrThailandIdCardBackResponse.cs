using System.Text.Json.Serialization;

namespace Erx.Verification.Domain.DataTransferObjects
{
    public class OcrThailandIdCardBackResponse
    {
        [JsonPropertyName("result")]
        public OcrThailandIdCardBackResult Result { get; set; }
    }

    public class OcrThailandIdCardBackResult
    {
        [JsonPropertyName("side")]
        public string Side { get; set; }
        [JsonPropertyName("card_number")]
        public string CardNumber { get; set; }
        [JsonPropertyName("laser_number")]
        public string LaserNumber { get; set; }
        [JsonPropertyName("confidence")]
        public OcrThailandIdCardBackConfidence Confidence { get; set; }
    }

    public class OcrThailandIdCardBackConfidence
    {
        [JsonPropertyName("card_number")]
        public float CardNumber { get; set; }
        [JsonPropertyName("laser_number")]
        public float LaserNumber { get; set; }
    }
}
