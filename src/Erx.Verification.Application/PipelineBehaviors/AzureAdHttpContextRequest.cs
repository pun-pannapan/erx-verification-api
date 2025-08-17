using System.Text.Json.Serialization;

namespace Erx.Verification.Application.PipelineBehaviors
{
    public abstract class AzureAdHttpContextRequest
    {
        [JsonIgnore]
        public string Name { get; set; }
    }
}
