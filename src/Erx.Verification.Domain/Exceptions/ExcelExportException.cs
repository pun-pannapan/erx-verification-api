namespace Erx.Verification.Domain.Exceptions
{
    public class ExcelExportException : ExceptionBase
    {
        public ExcelExportException() : base("Export file must be require attribute")
        {
        }
    }
}
