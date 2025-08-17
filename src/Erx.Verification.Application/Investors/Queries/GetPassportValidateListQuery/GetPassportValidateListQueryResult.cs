using Erx.Verification.Domain.Enums;
using System.Collections.Generic;

namespace Erx.Verification.Application.Investors.Queries.GetPassportValidateListQuery
{
    public class GetPassportValidateListQueryResult
    {
        public PassportValidateStatus? Status { get; set; }
        public string VerifiedBy { get; set; }
        public string VerifiedMessage { get; set; }
        public List<PassportValidateDetail> PassportValidateDetails { get; set; }
    }


    public class PassportValidateDetail
    {
        public string Id { get; set; }
        public PassportValidateType PassportValidateType { get; set; }
        public string InvestorId { get; set; }
        public string OktaId { get; set; }
        public string EmailAddress { get; set; }
        public int FuzzyRatio { get; set; }
        public string AccountStatus { get; set; }
    }
}
