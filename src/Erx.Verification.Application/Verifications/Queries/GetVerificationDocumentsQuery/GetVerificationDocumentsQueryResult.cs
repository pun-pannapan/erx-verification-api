using Erx.Verification.Application.KycOps.Queries.GetKycApplicationByIdQuery;
using Erx.Verification.Domain.Models.Verification;
using Erx.Verification.Domain.Models.Verification.Kyc;
using System;
using System.Collections.Generic;
using Passport = Erx.Verification.Domain.Models.Verification.Kyc.Passport;

namespace Erx.Verification.Application.Verifications.Queries.GetVerificationDocumentsQuery
{
    public class GetVerificationDocumentsQueryResult
    {
        public ExistingInformation ExistingInformation { get; set; }
        public List<VerificationDocument> VerificationDocuments { get; set; }
        public GeneralInformation? GeneralInformation { get; set; }
        public Passport? Passport { get; set; }
        public NationalIdCard? NationalIdCard { get; set; }
        public VerificationModel? Nfcpassport { get; set; }
        public IdentityThirdParty? IdentityThirdParty { get; set; }
    }

    public class ExistingInformation
    {
        public string InvestorId { get; set; }
        public string FullNameEn { get; set; }
        public string FullNameTh { get; set; }
        public string Nationality { get; set; }
        public string HouseRegistration { get; set; }
        public string ImageUrl { get; set; }
        public GovernmentDocument GovernmentDocument { get; set; }
    }

    public class VerificationDocument
    {
        public string ImageUrl { get; set; }
        public object Document { get; set; }
    }

    public class GovernmentDocument
    {
        public string Id { get; set; }
        public string NameTh { get; set; }
        public string FirstNameEn { get; set; }
        public string LastNameEn { get; set; }
        public DateTimeOffset? DateOfBirth { get; set; }
        public string IssueDate { get; set; }
        public string ExpiryDate { get; set; }
        public string CountryCode { get; set; }
        public string Laser { get; set; }
    }
}
