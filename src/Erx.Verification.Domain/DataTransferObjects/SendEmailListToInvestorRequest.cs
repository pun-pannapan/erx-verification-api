using System.Collections.Generic;

namespace Erx.Verification.Domain.DataTransferObjects
{
    public class SendEmailListToInvestorRequest
    {
        public string Subject { get; set; }
        public string Content { get; set; }
        public List<string> EmailList { get; set; }
    }
}
