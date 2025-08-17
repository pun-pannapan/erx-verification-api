using Erx.Verification.Domain.Models.Verification;
using System.Collections.Generic;
namespace Erx.Verification.Application.KycOps.Queries.GetPassportValidateByIdQuery
{
    public class GetPassportValidateByIdQueryResult
    {
        public PassportValidateDetail ExistingAccount { get; set; }
        public PassportValidateDetail Applicant { get; set; }

    }


    public class PassportValidateDetail
    {
        public string InvestorId { get; set; }
        public string PrimaryIdentificationNumber { get; set; }
        public string Nationality { get; set; }
        public string PassportImageUrl { get; set; }
        public Domain.Models.Verification.Kyc.Passport Passport { get; set; }
        public string NfcPassportImageUrl { get; set; }
        public Passport NfcPassport { get; set; }
        public List<OtherDocument> OtherDocuments { get; set; }
    }
    public class OtherDocument
    {
        public string ImageUrl { get; set; }
        public Document Document { get; set; }
    }

}
