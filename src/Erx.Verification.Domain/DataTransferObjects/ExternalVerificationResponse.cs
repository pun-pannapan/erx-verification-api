namespace Erx.Verification.Domain.DataTransferObjects
{
    public class ExternalVerificationResponse
    {
        public bool IsValid { get; set; }
        public bool IsError { get; set; }
        public string ErrorMessage { get; set; }
        public string Description { get; set; }
    }
}
