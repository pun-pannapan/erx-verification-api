using Erx.Verification.Domain.DataTransferObjects;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.Kyc;
using System;
using IdentityThirdParty = Erx.Verification.Domain.Models.Verification.Kyc.IdentityThirdParty;

namespace Erx.Verification.Application.KycOps.Queries.GetKycApplicationsQuery
{
    public class GetKycApplicationsQueryResult : PagingResponse<Application>
    {
    }

    public class Application
    {
        public string ApplicationId { get; set; }
        public string InvestorId { get; set; }
        public string OktaId { get; set; }
        public KycState State { get; set; }
        public string CustomerCode { get; set; }
        public string CustomerName { get; set; }
        public string TitleNameThai { get; set; }
        public string TitleNameEnglish { get; set; }
        public string FirstNameEnglish { get; set; }
        public string FirstNameThai { get; set; }
        public string MiddleNameEnglish { get; set; }
        public string MiddleNameThai { get; set; }
        public string LastNameEnglish { get; set; }
        public string LastNameThai { get; set; }
        public string CustomerType { get; set; }
        public string EmailAddress { get; set; }
        public int? RiskLevel { get; set; }
        public bool? IsThaiNationality { get; set; }
        public bool IsXdInvestor { get; set; }
        public bool? IsFatcaCompleted { get; set; }
        public string AccreditedInvestorType { get; set; }
        public IdentityStatus AccreditedInvestorStatus { get; set; }
        public string RejectReason { get; set; }
        public DateTime RegisteredDateTime { get; set; }
        public DateTime LastUpdateDateTime { get; set; }
        public DateTime? SubmittedDateTime { get; set; }
        public IdentityVerification ComplyAdvantage { get; set; }
        public IdentityVerification Led { get; set; }
        public IdentityVerification Dopa { get; set; }
        public MatiVerification Mati { get; set; }
        public RiskLevel3 RiskLevel3 { get; set; }
        public IdentityThirdParty IdentityThirdParty { get; set; }
        public KnowledgeTest KnowledgeTest { get; set; }
        public NewForeignerRegister NewForeignerRegister { get; set; }
    }
}
