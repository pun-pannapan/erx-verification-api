using Erx.Verification.Domain.Enums;
using System.Text.Json.Serialization;

namespace Erx.Verification.Domain.Models.Verification.Kyc
{
    public class RiskUpdateApprove
    {
        [JsonConverter(typeof(JsonStringEnumConverter))]
        [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
        public IdentityStatus Status { get; set; }

        public Approve Approve1 { get; set; }
        public Approve Approve2 { get; set; }
    }
}
