using System.Text.Json.Serialization;

namespace Erx.Verification.Application.PipelineBehaviors
{
    public class KycApplicationRequest : OktaHttpContextRequest
    {
        [JsonIgnore]
        public string ApplicationId { get; set; }
    }
}
