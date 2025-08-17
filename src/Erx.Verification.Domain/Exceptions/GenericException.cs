namespace Erx.Verification.Domain.Exceptions
{
    public class GenericException : ExceptionBase
    {
        public GenericException() : this(null) { }
        public GenericException(string message) : base(message) { }
    }
}
