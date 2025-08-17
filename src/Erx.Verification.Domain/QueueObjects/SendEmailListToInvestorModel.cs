using System.Collections.Generic;

namespace Erx.Verification.Domain.QueueObjects
{
    public class SendEmailListToInvestorModel : IQueueModel
    {
        public string Subject { get; set; }
        public string Content { get; set; }
        public string Name { get; set; }
        public List<string> EmailList { get; set; }
    }
}
