namespace Erx.Verification.Domain.Exceptions
{
    public class VerificationIncompleteOrPendingException : ExceptionBase
    {
        public VerificationIncompleteOrPendingException() : base("Verification is incomplete or pending")
        {

        }
    }
}
