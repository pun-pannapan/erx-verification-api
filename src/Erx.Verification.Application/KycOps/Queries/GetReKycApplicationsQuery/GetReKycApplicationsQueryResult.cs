using Erx.Verification.Domain.DataTransferObjects;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.Kyc;
using System;

namespace Erx.Verification.Application.KycOps.Queries.GetReKycApplicationsQuery
{
    public class GetReKycApplicationsQueryResult : PagingResponse<ReApplication>
    {
    }

    public class ReApplication
    {
        public string ApplicationId { get; set; }
        public string InvestorId { get; set; }
        public string OktaId { get; set; }
        public KycState State { get; set; }
        public string CustomerCode { get; set; }
        public string CustomerName { get; set; }
        public string FirstNameEnglish { get; set; }
        public string FirstNameThai { get; set; }
        public string MiddleNameEnglish { get; set; }
        public string MiddleNameThai { get; set; }
        public string LastNameEnglish { get; set; }
        public string LastNameThai { get; set; }
        public string CustomerType { get; set; }
        public string EmailAddress { get; set; }
        public bool? IsThaiNationality { get; set; }
        public bool IsXdInvestor { get; set; }
        public bool? IsFatcaCompleted { get; set; }
        public bool? IsHr02 { get; set; }
        public bool? IsHr08 { get; set; }
        public bool? IsSpouseHr02 { get; set; }
        public bool? IsSpouseHr08 { get; set; }
        public string AccreditedInvestorType { get; set; }
        public IdentityStatus AccreditedInvestorStatus { get; set; }
        public string RejectReason { get; set; }
        public DateTime RegisteredDateTime { get; set; }
        public DateTime LastUpdateDateTime { get; set; }
        public DateTime? SubmittedDateTime { get; set; }
        public string LastUpdatedBy { get; set; }
        public IdentityVerification ComplyAdvantage { get; set; }
        public IdentityVerification Led { get; set; }
        public IdentityVerification Dopa { get; set; }
        public MatiVerification Mati { get; set; }
        public RiskLevel3 RiskLevel3 { get; set; }
    }
}
