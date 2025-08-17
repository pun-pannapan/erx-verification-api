namespace Erx.Verification.Domain.Exceptions
{
    public class TokenIssuedException : ExceptionBase
    {
        public TokenIssuedException() : base("Token has already been issued")
        {

        }
    }
}
