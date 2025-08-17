using System.Text.Json.Serialization;

namespace Erx.Verification.Domain.DataTransferObjects
{
    public class OcrPassportResponse
    {
        [JsonPropertyName("result")]
        public OcrPassportResult Result { get; set; }
    }

    public class OcrPassportResult
    {
        [JsonPropertyName("country_code")]
        public string CountryCode { get; set; }
        [JsonPropertyName("surname")]
        public string Surname { get; set; }
        [JsonPropertyName("given_name")]
        public string GivenName { get; set; }
        [JsonPropertyName("passport_number")]
        public string PassportNumber { get; set; }
        [JsonPropertyName("date_of_birth")]
        public string DateOfBirth { get; set; }
        [JsonPropertyName("sex")]
        public string Sex { get; set; }
        [JsonPropertyName("date_of_expiry")]
        public string DateOfExpiry { get; set; }
        [JsonPropertyName("machine_code")]
        public string MachineCode { get; set; }
        [JsonPropertyName("machine_code2")]
        public string MachineCode2 { get; set; }
        [JsonPropertyName("extra_info")]
        public ExtraInfo ExtraInfo { get; set; }
        [JsonPropertyName("confidence")]
        public OcrPassportConfidence Confidence { get; set; }
    }

    public class ExtraInfo
    {
    }

    public class OcrPassportConfidence
    {
        [JsonPropertyName("country_code")]
        public float CountryCode { get; set; }
        [JsonPropertyName("surname")]
        public float Surname { get; set; }
        [JsonPropertyName("given_name")]
        public float GivenName { get; set; }
        [JsonPropertyName("passport_number")]
        public float PassportNumber { get; set; }
        [JsonPropertyName("date_of_birth")]
        public float DateOfBirth { get; set; }
        [JsonPropertyName("sex")]
        public float Sex { get; set; }
        [JsonPropertyName("date_of_expiry")]
        public float DateOfExpiry { get; set; }
        [JsonPropertyName("machine_code")]
        public float MachineCode { get; set; }
        [JsonPropertyName("machine_code2")]
        public float MachineCode2 { get; set; }
    }
}
