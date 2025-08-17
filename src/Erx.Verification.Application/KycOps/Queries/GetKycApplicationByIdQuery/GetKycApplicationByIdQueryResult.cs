using Erx.Verification.Application.Kyc.Internal.Queries.GetNfcPassprotQuery;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.Kyc;
using Erx.Verification.Domain.Models.Verification.MasterData;
using System;
using System.Collections.Generic;
using Passport = Erx.Verification.Domain.Models.Verification.Kyc.Passport;

namespace Erx.Verification.Application.KycOps.Queries.GetKycApplicationByIdQuery
{
    public class GetKycApplicationByIdQueryResult
    {
        public string Id { get; set; }
        public string OktaId { get; set; }
        public string InvestorId { get; set; }
        public bool IsEditing { get; set; }
        public IEnumerable<string> ImageUrls { get; set; }
        public GeneralInformation GeneralInformation { get; set; }
        public Identification Identification { get; set; }
        public Address CurrentAddress { get; set; }
        public Address WorkAddress { get; set; }
        public Address HouseRegisteredAddress { get; set; }
        public OccupationInformation Occupation { get; set; }
        public FamilyInformation Family { get; set; }
        public FatcaInformation Fatca { get; set; } = null;
        public Verification Verification { get; set; }
        public Risk Risk { get; set; }
        public int SuitabilityScore { get; set; }
        public bool IsXdInvestor { get; set; }
        public string AccreditedInvestorType { get; set; }
        public bool? Hr02 { get; set; }
        public bool? Hr08 { get; set; }
        public bool? SpouseHr02 { get; set; }
        public bool? SpouseHr08 { get; set; }
        public IdentityThirdParty IdentityThirdParty { get; set; }
        public KnowledgeTest KnowledgeTest { get; set; }
        public Passport? Passport { get; set; }
        public NationalIdCard? NationalIdCard { get; set; }
        //public VerificationModel? Nfcpassport { get; set; }
        public List<PassportDocument>? Nfcpassport { get; set; }
        public ForeignerDocumentVerificationStatus? DocumentVerificationStatus { get; set; }
    }

    public class GeneralInformation
    {
        public DateTime? SubmittedDateTime { get; set; }
        public DateTime DateOfBirth { get; set; }
        public MasterDataWithDescription Title { get; set; }
        public string FirstNameEnglish { get; set; }
        public string FirstNameThai { get; set; }
        public string MiddleNameEnglish { get; set; }
        public string MiddleNameThai { get; set; }
        public string LastNameEnglish { get; set; }
        public string LastNameThai { get; set; }
        public string EmailAddress { get; set; }
        public string MobilePhone { get; set; }
        public NationalityMasterData Nationality { get; set; }
    }

    public class Identification
    {
        public string Id { get; set; }
        public string LaserId { get; set; }
        public string ThaiTaxId { get; set; }
        public DateTime? DateOfExpiry { get; set; }
    }

    public class Address
    {
        public CountryMasterData Country { get; set; }
        public Domain.Models.Verification.MasterData.MasterData Province { get; set; }
        public Domain.Models.Verification.MasterData.MasterData District { get; set; }
        public SubDistrictMasterData SubDistrict { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string AddressNumber { get; set; }
        public string City { get; set; }
        public string StateProvince { get; set; }
        public string PostalCode { get; set; }
    }

    public class OccupationInformation
    {
        public MasterDataWithDescription Occupation { get; set; }
        public MasterDataWithDescription BusinessType { get; set; }
        public MasterDataWithDescription JobTitle { get; set; }
        public string CompanyName { get; set; }
        public IncomeInformation IncomeInformation { get; set; }
        public MasterDataWithDescription InvestmentObjective { get; set; }
    }

    public class FamilyInformation
    {
        public bool IsMarried { get; set; }
        public Spouse Spouse { get; set; }
    }

    public class Spouse
    {
        public bool? IsRisk3Occupation { get; set; }
        public MasterDataWithDescription Title { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string CompanyName { get; set; }
        public MasterDataWithDescription Occupation { get; set; }
        public MasterDataWithDescription BusinessType { get; set; }
        public MasterDataWithDescription JobTitle { get; set; }
    }

    public class FatcaInformation
    {
        public bool? IsUsCitizen { get; set; }
        public bool? IsPermanentResident { get; set; }
        public bool? IsUsTaxPayer { get; set; }
        public bool? IsSurrenderedCitizenship { get; set; }
        public bool? IsAcceptedTermsAndConditions { get; set; }
        public bool IsW9Verified { get; set; }
        public bool IsW8Verified { get; set; }
        public bool IsSurrenderCitizenshipVerified { get; set; }
    }

    public class Verification
    {
        public IdentityStatus Mati { get; set; }
        public IdentityStatus Led { get; set; }
        public IdentityStatus Dopa { get; set; }
        public IdentityStatus ComplyAdvantage { get; set; }
        public IdentityStatus AccreditedInvestorStatus { get; set; }
    }

    public class Risk
    {
        public bool IsPep { get; set; }
        public MasterDataWithDescription Relationship { get; set; }
        public string Name { get; set; }

        public bool IsAml { get; set; }
        public string Description { get; set; }
        public string Year { get; set; }

        public int RiskLevel { get; set; }
        public List<string> RiskLevel3Reasons { get; set; }
    }
}
