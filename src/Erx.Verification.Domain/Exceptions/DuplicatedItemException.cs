namespace Erx.Verification.Domain.Exceptions
{
    public class DuplicatedItemException : ExceptionBase
    {
        public DuplicatedItemException() : base("Duplicated item is not allowed")
        {
        }
    }
}
