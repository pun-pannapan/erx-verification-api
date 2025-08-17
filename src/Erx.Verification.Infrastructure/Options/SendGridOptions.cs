namespace Erx.Verification.Infrastructure.Options
{
    internal class SendGridOptions
    {
        public string FromEmail { get; set; }
        public string FromName { get; set; }
        public string PendingInvestorNotificationTemplateId { get; set; }
        public string IdentityVerificationSuccessTemplateId { get; set; }
        public string TradeConfirmationTemplateId { get; set; }
        public string RenewKycTemplateId { get; set; }
        public string RejectEmailTemplateId { get; set; }
        public string RenewKycUrl { get; set; }
    }
}
