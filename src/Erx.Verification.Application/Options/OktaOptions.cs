namespace Erx.Verification.Application.Options
{
    public class OktaOptions
    {
        public string OktaDomain { get; set; }
        public string Audience { get; set; }
        public string AuthorizationServerId { get; set; }
        public bool IsPhoneDuplicateCheck { get; set; }
    }
}
