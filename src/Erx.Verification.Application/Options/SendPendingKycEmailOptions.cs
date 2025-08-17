using System.Collections.Generic;

namespace Erx.Verification.Application.Options
{
    public class SendPendingKycEmailOptions
    {
        public string TemplateId { get;set;}
        public HashSet<int> DaysToSend {get;set;}
    }
}
