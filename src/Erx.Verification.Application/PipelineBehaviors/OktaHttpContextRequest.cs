using System.Text.Json.Serialization;

namespace Erx.Verification.Application.PipelineBehaviors
{
    public abstract class OktaHttpContextRequest
    {
        [JsonIgnore]
        public string OktaId { get; set; }
        [JsonIgnore]
        public string InvestorId { get; set; }
        [JsonIgnore]
        public string InvestorGuid { get; set; }
    }
}
