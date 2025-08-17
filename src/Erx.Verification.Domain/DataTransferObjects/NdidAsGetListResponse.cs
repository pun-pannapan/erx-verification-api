using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Erx.Verification.Domain.DataTransferObjects
{
    public class NdidAsGetListResponse
    {
        [JsonPropertyName("header")]
        public NdidGetListHeaderResponse Header { get; set; }

        [JsonPropertyName("data_request_list")]
        public List<DataAsRequestList> DataRequestLists { get; set; }
    }

    public class DataAsRequestList
    {
        [JsonPropertyName("node_id")]
        public string NodeId { get; set; }

        [JsonPropertyName("node_name")]
        public string NodeNameString { get; set; }

        [JsonIgnore]
        public NodeName NodeName { get; set; }

        [JsonPropertyName("min_ial")]
        public decimal MinIal { get; set; }

        [JsonPropertyName("min_aal")]
        public decimal MinAal { get; set; }

        [JsonPropertyName("supported_namespace_list")]
        public List<string> SupportedNamespaceList { get; set; }
    }

    public class NodeName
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
}
