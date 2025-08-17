namespace Erx.Verification.Domain.Exceptions
{
    public class VerificationCompletedException : ExceptionBase
    {
        public VerificationCompletedException() : base("Verification has been completed (Approved / Rejected)") { }
    }
}
