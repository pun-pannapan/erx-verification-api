using Erx.Verification.Domain.Models.Verification.Kyc;
using Erx.Verification.Domain.Models.Verification.MasterData;
using System;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetSummaryQuery
{
    public class GetSummaryQueryResult
    {
        public Identity Identity { get; set; }
        public Address HouseRegisteredAddress { get; set; }
        public Address CurrentAddress { get; set; }
        public OccupationInformation Occupation { get; set; }
        public FamilyInformation FamilyInformation { get; set; }
        public Fatca Fatca { get; set; }
        public SuitabilityTest SuitabilityTest { get; set; }
        public KnowledgeTest KnowledgeTest { get; set; }
    }

    public class Identity
    {
        public string IdCardNumber { get; set; }
        public string LaserId { get; set; }
        public string PassportNumber { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string ThaiTaxId { get; set; }
        public MasterDataWithDescription Title { get; set; }
        public string FirstNameEnglish { get; set; }
        public string MiddleNameEnglish { get; set; }
        public string LastNameEnglish { get; set; }
        public string FirstNameThai { get; set; }
        public string MiddleNameThai { get; set; }
        public string LastNameThai { get; set; }
        public DateTime DateOfBirth { get; set; }
        public NationalityMasterData Nationality { get; set; }
    }

    public class Address
    {
        public CountryMasterData Country { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string AddressNumber { get; set; }
        public Domain.Models.Verification.MasterData.MasterData Province { get; set; }
        public Domain.Models.Verification.MasterData.MasterData District { get; set; }
        public SubDistrictMasterData SubDistrict { get; set; }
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
        public Address Address { get; set; }
        public IncomeInformation IncomeInformation { get; set; }
        public Domain.Models.Verification.MasterData.MasterData EducationLevel { get; set; }
        public MasterDataWithDescription InvestmentObjective { get; set; }
    }

    public class Fatca
    {
        public bool? IsUsCitizen { get; set; }
        public bool? IsPermanentResident { get; set; }
        public bool? IsUsTaxPayer { get; set; }
        public bool? IsSurrenderedCitizenship { get; set; }
        public bool? IsAcceptedTermsAndConditions { get; set; }
    }

    public class SuitabilityTest
    {
        public int Score { get; set; }
    }

    public class FamilyInformation
    {
        public bool? IsMarried { get; set; }

        public MasterDataWithDescription Title { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }

        public bool? IsRisk3Occupation { get; set; }
        public MasterDataWithDescription Occupation { get; set; }
        public MasterDataWithDescription BusinessType { get; set; }
        public MasterDataWithDescription JobTitle { get; set; }
        public string CompanyName { get; set; }

        public bool? IsPep { get; set; }
        public string Name { get; set; }
        public MasterDataWithDescription Relationship { get; set; }

        public bool? IsAml { get; set; }
        public string AmlDescription { get; set; }
        public string AmlYear { get; set; }
        public bool IsUltimateBeneficialOwner { get; set; }
    }
}
