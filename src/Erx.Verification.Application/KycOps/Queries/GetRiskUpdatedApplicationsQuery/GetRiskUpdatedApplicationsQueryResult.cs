using Erx.Verification.Domain.DataTransferObjects;
using System;

namespace Erx.Verification.Application.KycOps.Queries.GetRiskUpdatedApplicationsQuery
{
    public class GetRiskUpdatedApplicationsQueryResult : PagingResponse<RiskUpdatedApplication>
    {
    }

    public class RiskUpdatedApplication
    {
        public string ApplicationId { get; set; }
        public string InvestorId { get; set; }
        public string OktaId { get; set; }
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
        public string RejectReason { get; set; }
        public DateTime RegisteredDateTime { get; set; }
        public DateTime LastUpdateDateTime { get; set; }
        public DateTime? SubmittedDateTime { get; set; }
        public int? PreviousRiskLevel { get; set; }
        public int? CurrentRiskLevel { get; set; }
        public string LastUpdatedBy { get; set; }
    }
}
