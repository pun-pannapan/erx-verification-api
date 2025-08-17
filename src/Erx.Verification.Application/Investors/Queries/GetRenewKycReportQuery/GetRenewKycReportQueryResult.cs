using System;

namespace Erx.Verification.Application.Investors.Queries.GetRenewKycReportQuery
{
    public class GetRenewKycReportQueryResult
    {
        public int Order { get; set; }
        public string InvestorId { get; set; }
        public string FullNameTh { get; set; }
        public string FullNameEn { get; set; }
        public string Nationality { get; set; }
        public string CustomerType { get; set; }
        public string Email { get; set; }
        public int? RiskLevel { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public DateTime? NextTestDate { get; set; }
        public DateTime? AccountOpenedDate { get; set; }
        public bool IsLockedAccount { get; set; }
        public DateTime? LockAccountDate { get; set; }
    }
}
