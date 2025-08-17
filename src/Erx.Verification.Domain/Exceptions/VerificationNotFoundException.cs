namespace Erx.Verification.Domain.Exceptions
{
    public class VerificationNotFoundException : ExceptionBase
    {
        public VerificationNotFoundException() : base("Verification not found") { }
    }
}
