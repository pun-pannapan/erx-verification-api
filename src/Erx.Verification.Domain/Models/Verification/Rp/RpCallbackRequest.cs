using Erx.Verification.Domain.Attributes;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Erx.Verification.Domain.Models.Verification.Rp
{
    public class RpCallbackRequest : IBaseModel
    {
        public string Id { get; set; }
        public string PartnerTxnUid { get; set; }
        public string PartnerId { get; set; }
        public DateTime? RequestDt { get; set; }
        public string PartnerNodeId { get; set; }
        public string Type { get; set; }
        public string ReferenceId { get; set; }
        public string RequestId { get; set; }
        public string CreationBlockHeight { get; set; }
        public bool? Success { get; set; }

        [JsonNumberHandling(JsonNumberHandling.Strict)]
        [JsonPropertyName("mode")]
        public int? Mode { get; set; }
        public string RequestMessageHash { get; set; }

        [JsonNumberHandling(JsonNumberHandling.Strict)]
        [JsonPropertyName("minIal")]
        public double? MinIal { get; set; }

        [JsonNumberHandling(JsonNumberHandling.Strict)]
        [JsonPropertyName("minAal")]
        public double? MinAal { get; set; }

        [JsonNumberHandling(JsonNumberHandling.Strict)]
        [JsonPropertyName("minIdp")]
        public int? MinIdp { get; set; }
        public List<string> IdpIdList { get; set; }

        [JsonPropertyName("responseList")]
        public List<ResponseList> ResponseList { get; set; }
        public List<DataRequestList> DataRequestList { get; set; }
        public int? RequestTimeout { get; set; }
        public string Status { get; set; }
        public bool? Closed { get; set; }
        public bool? TimedOut { get; set; }
        public string RequestType { get; set; }
        public string BlockHeight { get; set; }
        public NdidError Error { get; set; }
    }

    [ContainerName("rp-callback-request")]
    public class RpCallbackRequestLog : IBaseModel
    {
        public string Id { get; set; }
        public string RequestJson { get; set; }
        public string Endpoint { get; set; }
        public DateTime CreateTime { get; set; }
    }
    public class NdidError
    {
        public int Code { get; set; }
        public string Message { get; set; }
    }
    public class ResponseList
    {
        public double? Ial { get; set; }
        public double? Aal { get; set; }
        public string Status { get; set; }
        public int ErrorCode { get; set; }
        public string Signature { get; set; }
        public string IdpId { get; set; }
        public bool? ValidSignature { get; set; }
        public bool? ValidIal { get; set; }
    }
    public class DataRequestList
    {
        public string ServiceId { get; set; }
        public List<string> AsIdList { get; set; }
        public int? MinAs { get; set; }
        public string RequestParamsHash { get; set; }
        public List<DataRequestResponseList> ResponseList { get; set; }
    }
    public class DataRequestResponseList
    {
        public string AsId { get; set; }
        public bool? Signed { get; set; }
        public bool? ReceivedData { get; set; }
        public int? ErrorCode { get; set; }
    }
}
