using Erx.Verification.Domain.Attributes;
using Erx.Verification.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Erx.Verification.Domain.Models.Verification
{
    [ContainerName("investor-verifications")]
    public class VerificationModel : IBaseModel
    {
        public string Id { get; set; }
        [PartitionKey]
        public string InvestorId { get; set; }
        public DateTime CreatedDateTime { get; set; }
        public DateTime? LastUpdateDateTime { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
        public VerificationChannel Channel { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
        public VerificationStatus Status { get; set; }
        public string RejectReason { get; set; }
        public string UploadedBy { get; set; }
        public DateTime UploadedDateTime { get; set; }
        public string VerifiedBy { get; set; }
        public string Token { get; set; }
        public List<object> Documents { get; set; }
    }
}
