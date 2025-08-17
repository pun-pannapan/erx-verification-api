using System;
using System.Text.Json.Serialization;

namespace Erx.Verification.Domain.DataTransferObjects
{
    public class NdidRequest
    {
        [JsonPropertyName("header")]
        public NdidHeaderRequest Header { get; set; }

        [JsonPropertyName("partner_node_id")]
        public string PartnerNodeId { get; set; }

        [JsonPropertyName("namespace")]
        public string NameSpace { get; set; }

        [JsonPropertyName("identifier")]
        public string Identifier { get; set; }

        [JsonPropertyName("min_ial")]
        public decimal MinIal { get; set; }

        [JsonPropertyName("min_aal")]
        public decimal MinAal { get; set; }

        [JsonPropertyName("on_the_fly_support")]
        public bool? OnTheFlySupport { get; set; }

        [JsonPropertyName("mode")]
        public int? Mode { get; set; }

        [JsonPropertyName("filter_for_node_id")]
        public string FilterForNodeId { get; set; }
    }

    public class NdidHeaderRequest
    {
        [JsonPropertyName("request_tran_id")]
        public string RequestTranId { get; set; }

        [JsonPropertyName("request_datetime")]
        public string RequestDatetime { get; set; }

        [JsonPropertyName("partner_id")]
        public string PartnerId { get; set; }

        [JsonPropertyName("partner_secret")]
        public string PartnerSecret { get; set; }
    }
}
