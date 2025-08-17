using System;
using System.Text.Json.Serialization;

namespace Erx.Verification.Domain.Models.Verification.Kyc
{
    public class MatiWebhook
    {
        [JsonPropertyName("metadata")]
        public MetaData Metadata { get; set; }
        [JsonPropertyName("resource")]
        public string Resource { get; set; }
        [JsonPropertyName("eventName")]
        public string EventName { get; set; }
        [JsonPropertyName("flowId")]
        public string FlowId { get; set; }
        [JsonPropertyName("timestamp")]
        public DateTime Timestamp { get; set; }
        [JsonPropertyName("step")]
        public Step Step { get; set; }
        [JsonPropertyName("status")]
        public string Status { get; set; }
        [JsonPropertyName("identityStatus")]
        public string IdentityStatus { get; set; }
    }

    public class Step
    {
        [JsonPropertyName("status")]
        public int Status { get; set; }
        [JsonPropertyName("id")]
        public string Id { get; set; }
        [JsonPropertyName("error")]
        public Error Error { get; set; }
        [JsonPropertyName("documentType")]
        public string DocumentType { get; set; }
    }

    public class Error
    {
        [JsonPropertyName("identityStatus")]
        public string Type { get; set; }
        [JsonPropertyName("code")]
        public string Code { get; set; }
        [JsonPropertyName("message")]
        public string Message { get; set; }
    }

    public class MetaData
    {
        [JsonPropertyName("environment")]
        public string Environment { get; set; }
        [JsonPropertyName("investorId")]
        public string InvestorId { get; set; }
        [JsonPropertyName("applicationId")]
        public string ApplicationId { get; set; }
        [JsonPropertyName("matiRefId")]
        public string MatiReferenceId { get; set; }
    }
}
