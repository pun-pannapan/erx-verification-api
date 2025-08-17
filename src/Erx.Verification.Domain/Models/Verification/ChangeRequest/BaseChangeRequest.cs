using Erx.Verification.Domain.Attributes;
using System;
using System.Text.Json.Serialization;

namespace Erx.Verification.Domain.Models.Verification.ChangeRequest
{
    [ContainerName("change-request")]
    public abstract class BaseChangeRequest : IBaseModel
    {
        public string Id { get; set; }
        [PartitionKey]
        public string PartitionKey { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
        public ChangeRequestStatus Status { get; set; }
        public string RejectReason { get; set; }
        public string RequestedBy { get; set; }
        public string UpdatedStatusBy { get; set; }
        public DateTime CreatedDateTime { get; set; }
        public DateTime LastUpdatedDateTime { get; set; }
    }
}
