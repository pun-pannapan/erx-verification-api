using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Erx.Verification.Domain.DataTransferObjects
{
    public class NdidGetListResponse
    {
        [JsonPropertyName("header")]
        public NdidGetListHeaderResponse Header { get; set; }

        [JsonPropertyName("data_request_list")]
        public List<DataRequestList> DataRequestLists { get; set; }
    }

    public class NdidGetListHeaderResponse
    {

        [JsonPropertyName("request_tran_id")]
        public string RequestTranId { get; set; }

        [JsonPropertyName("response_tran_id")]
        public string ResponseTranId { get; set; }

        [JsonPropertyName("response_datetime")]
        public string ResponseDatetime { get; set; }

        [JsonPropertyName("response_code")]
        public string ResponseCode { get; set; }

        [JsonPropertyName("response_desc")]
        public string ResponseDesc { get; set; }
    }

    public class DataRequestList
    {
        [JsonPropertyName("node_id")]
        public string NodeId { get; set; }

        [JsonPropertyName("node_name")]
        public string NodeName { get; set; }

        [JsonPropertyName("max_ial")]
        public decimal MaxIal { get; set; }

        [JsonPropertyName("max_aal")]
        public decimal maxAal { get; set; }

        [JsonPropertyName("on_the_fly_support")]
        public bool OnTheFlySupport { get; set; }

        [JsonPropertyName("supported_request_message_data_url_type_list")]
        public List<string> SupportedRequestMessage { get; set; }

        [JsonPropertyName("agent")]
        [JsonConverter(typeof(StringOrBooleanConverter))]
        public bool Agent { get; set; }

        [JsonPropertyName("mode_list")]
        public List<int> ModeList { get; set; }

        [JsonPropertyName("ial")]
        public decimal Ial { get; set; }

        [JsonPropertyName("lial")]
        public bool Lial { get; set; }

        [JsonPropertyName("laal")]
        public bool Laal { get; set; }
    }

    public class NdidNodeName
    {
        [JsonPropertyName("industry_code")]
        public string IndustryCode { get; set; }

        [JsonPropertyName("company_code")]
        public string CompanyCode { get; set; }

        [JsonPropertyName("marketing_name_th")]
        public string MarketingNameTh { get; set; }

        [JsonPropertyName("marketing_name_en")]
        public string MarketingNameEn { get; set; }

        [JsonPropertyName("proxy_or_subsidiary_name_th")]
        public string ProxyOrSubsidiaryNameTh { get; set; }

        [JsonPropertyName("proxy_or_subsidiary_name_en")]
        public string ProxyOrSubsidiaryNameEn { get; set; }

        [JsonPropertyName("role")]
        public string Role { get; set; }

        [JsonPropertyName("running")]
        public string Running { get; set; }
    }

    public class StringOrBooleanConverter : JsonConverter<bool>
    {
        public override bool Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)

        {
            if (reader.TokenType == JsonTokenType.String)
            {
                string value = reader.GetString();

                if (bool.TryParse(value, out bool result))
                {
                    return result;
                }
                else
                {
                    throw new JsonException($"Invalid boolean string: {value}");
                }
            }
            else if (reader.TokenType == JsonTokenType.True || reader.TokenType == JsonTokenType.False)
            {
                return reader.GetBoolean();
            }
            else
            {
                throw new JsonException("Unexpected token type for boolean.");
            }
        }

        public override void Write(Utf8JsonWriter writer, bool value, JsonSerializerOptions options)
        {
            writer.WriteBooleanValue(value);

        }
    }
}
