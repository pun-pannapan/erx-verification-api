namespace Erx.Verification.Domain.DataTransferObjects
{
    public class IdentityCheckResponse
    {
        public bool IsValidIdentity { get; set; }
        public bool IsRequestSuccess { get; set; }
        public string ErrorMessage { get; set; }
    }
}
