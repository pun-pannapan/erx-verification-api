using System;
using System.Text.Json.Serialization;

namespace Erx.Verification.Domain.Models.Verification.Kyc
{
    public class Approve
    {
        [JsonConverter(typeof(JsonStringEnumConverter))]
        [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
        public ApproveStatus Status { get; set; }
        public string Name { get; set; }
        public string Reason { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime DateTime { get; set; }
    }
}
