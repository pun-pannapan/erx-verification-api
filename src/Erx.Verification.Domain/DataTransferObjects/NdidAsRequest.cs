using System;
using System.Text.Json.Serialization;

namespace Erx.Verification.Domain.DataTransferObjects
{
    public class NdidAsRequest
    {
        [JsonPropertyName("header")]
        public NdidHeaderRequest Header { get; set; }

        [JsonPropertyName("partner_node_id")]
        public string PartnerNodeId { get; set; }

        [JsonPropertyName("namespace")]
        public string NameSpace { get; set; }

        [JsonPropertyName("identifier")]
        public string Identifier { get; set; }

        [JsonPropertyName("service_id")]
        public string ServiceId { get; set; }
    }
}
