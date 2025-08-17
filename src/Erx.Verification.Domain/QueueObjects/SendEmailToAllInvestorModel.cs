namespace Erx.Verification.Domain.QueueObjects
{
    public class SendEmailToAllInvestorModel : IQueueModel
    {
        public string Subject { get; set; }
        public string Content { get; set; }
        public string Name { get; set; }
    }
}
