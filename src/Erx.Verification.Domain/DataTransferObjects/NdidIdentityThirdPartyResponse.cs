using System;
using System.Text.Json.Serialization;

namespace Erx.Verification.Domain.DataTransferObjects
{
    public class IdentityThirdParty
    {
        public NdidResponse Ndid { get; set; }
    }

    public class NdidResponse
    {
        public string ReferenceId { get; set; }

        [JsonPropertyName("erxReferenceId")]
        public string? ERXReferenceId { get; set; }

        [JsonPropertyName("isAcceptTnC")]
        public bool IsAcceptedNdidTermsAndConditions { get; set; }

        [JsonPropertyName("expireAt")]
        public int RemainingExpireInSecond { get; set; }

        [JsonPropertyName("idpData")]
        public IdpResponse Idp { get; set; }

        [JsonPropertyName("namespace")]
        public string NameSpace { get; set; }
        public string Identifier { get; set; }
        public string RequestId { get; set; }
        public NdidMessageResponse RequestMessage { get; set; }
        public NdidStatusResponse Status { get; set; }
        public DateTime? TransactionDateTime { get; set; }
    }
    public class NdidMessageResponse
    {
        public string Th { get; set; }
        public string En { get; set; }
    }
    public class NdidStatusResponse
    {
        [JsonPropertyName("messageCode")]
        public int StatusCode { get; set; }
        public string? StatusNameDisplay { get; set; }
        public NdidMessageResponse? Message { get; set; }
    }
    public class IdpResponse
    {
        public string NodeId { get; set; }
        public string NodeName { get; set; }
        public string AppName { get; set; }
        public string NodeImage { get; set; }
        public SupportInformation Information { get; set; }
    }

    public class SupportInformation
    {
        [JsonPropertyName("th")]
        public string Th { get; set; }
        [JsonPropertyName("en")]
        public string En { get; set; }
    }
}
