namespace Erx.Verification.Domain.Exceptions
{
    public class MatiContentException : ExceptionBase
    {
        public MatiContentException() : this(null) { }
        public MatiContentException(string message) : base(message) { }
    }
}
