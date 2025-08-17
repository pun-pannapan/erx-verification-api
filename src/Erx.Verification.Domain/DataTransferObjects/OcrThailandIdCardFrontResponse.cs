using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Erx.Verification.Domain.DataTransferObjects
{
    public class OcrThailandIdCardFrontResponse
    {
        [JsonPropertyName("result")]
        public OcrThailandIdCardFrontResult Result { get; set; }
    }

    public class OcrThailandIdCardFrontResult
    {
        [JsonIgnore]
        public string InvestorGuid { get; set; }
        [JsonIgnore]
        public string InvestorId { get; set; }

        [JsonPropertyName("side")]
        public string Side { get; set; }
        [JsonPropertyName("id_number")]
        public string IdNumber { get; set; }
        [JsonPropertyName("name_th")]
        public string NameTh { get; set; }
        [JsonPropertyName("first_name_en")]
        public string FirstNameEn { get; set; }
        [JsonPropertyName("last_name_en")]
        public string LastNameEn { get; set; }
        [JsonPropertyName("date_of_birth_th")]
        public string DateOfBirthTh { get; set; }
        [JsonPropertyName("date_of_birth_en")]
        public string DateOfBirthEn { get; set; }
        [JsonPropertyName("religion_th")]
        public string ReligionTh { get; set; }
        [JsonPropertyName("address_th")]
        public string AddressTh { get; set; }
        [JsonPropertyName("date_of_issue_th")]
        public string DateOfIssueTh { get; set; }
        [JsonPropertyName("date_of_issue_en")]
        public string DateOfIssueEn { get; set; }
        [JsonPropertyName("date_of_expiry_th")]
        public string DateOfExpiryTh { get; set; }
        [JsonPropertyName("date_of_expiry_en")]
        public string DateOfExpiryEn { get; set; }
        [JsonPropertyName("serial_number")]
        public string SerialNumber { get; set; }
        [JsonPropertyName("confidence")]
        public OcrThailandIdCardFrontConfidence Confidence { get; set; }
        [JsonPropertyName("text_location")]
        public TextLocation TextLocation { get; set; }
    }

    public class OcrThailandIdCardFrontConfidence
    {
        [JsonPropertyName("id_number")]
        public float IdNumber { get; set; }
        [JsonPropertyName("name_th")]
        public float NameTh { get; set; }
        [JsonPropertyName("first_name_en")]
        public float FirstNameEn { get; set; }
        [JsonPropertyName("last_name_en")]
        public float LastNameEn { get; set; }
        [JsonPropertyName("date_of_birth_th")]
        public float DateOfBirthTh { get; set; }
        [JsonPropertyName("date_of_birth_en")]
        public float DateOfBirthEn { get; set; }
        [JsonPropertyName("religion_th")]
        public float ReligionTh { get; set; }
        [JsonPropertyName("address_th")]
        public float AddressTh { get; set; }
        [JsonPropertyName("date_of_issue_th")]
        public float DateOfIssueTh { get; set; }
        [JsonPropertyName("date_of_issue_en")]
        public float DateOfIssueEn { get; set; }
        [JsonPropertyName("date_of_expiry_th")]
        public float DateOfExpiryTh { get; set; }
        [JsonPropertyName("date_of_expiry_en")]
        public float DateOfExpiryEn { get; set; }
        [JsonPropertyName("serial_number")]
        public float SerialNumber { get; set; }
    }

    public class TextLocation
    {
        [JsonPropertyName("id_number")]
        public List<List<int>> IdNumber { get; set; }
        [JsonPropertyName("name_th")]
        public List<List<int>> NameTh { get; set; }
        [JsonPropertyName("first_name_en")]
        public List<List<int>> FirstNameEn { get; set; }
        [JsonPropertyName("last_name_en")]
        public List<List<int>> LastNameEn { get; set; }
        [JsonPropertyName("date_of_birth_th")]
        public List<List<int>> DateOfBirthTh { get; set; }
        [JsonPropertyName("date_of_birth_en")]
        public List<List<int>> DateOfBirthEn { get; set; }
        [JsonPropertyName("religion_th")]
        public List<List<int>> ReligionTh { get; set; }
        [JsonPropertyName("address_th")]
        public List<List<int>> AddressTh { get; set; }
        [JsonPropertyName("date_of_issue_th")]
        public List<List<int>> DateOfIssueTh { get; set; }
        [JsonPropertyName("date_of_issue_en")]
        public List<List<int>> DateOfIssueEn { get; set; }
        [JsonPropertyName("date_of_expiry_th")]
        public List<List<int>> DateOfExpiryTh { get; set; }
        [JsonPropertyName("date_of_expiry_en")]
        public List<List<int>> DateOfExpiryEn { get; set; }
        [JsonPropertyName("serial_number")]
        public List<List<int>> SerialNumber { get; set; }
    }
}
