namespace Erx.Verification.Application.PipelineBehaviors
{
    public class UpdateKycApplicationRequest : KycApplicationRequest
    {
        public string NextState { get; set; }
    }
}
