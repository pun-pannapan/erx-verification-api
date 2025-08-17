using Erx.Verification.Domain.Attributes;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Exchange;
using Erx.Verification.Domain.Models.Verification.KnowledgeTest;
using Erx.Verification.Domain.Models.Verification.MasterData;
using Erx.Verification.Domain.Models.Verification.PassportValidateList;
using System;
using System.ComponentModel;
using System.Text.Json.Serialization;

namespace Erx.Verification.Domain.Models.Verification.Kyc
{
    [ContainerName("kyc")]
    public class
        KycApplication : IBaseModel
    {
        public string Id { get; set; }
        public string InvestorId { get; set; }
        public string OktaId { get; set; }
        public bool IsRenewKyc { get; set; }
        public int? CurrentVerificationLevel { get; set; }
        public bool IsXdInvestor { get; set; }
        public DateTime RiskDate { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
        public KycState State { get; set; }

        public DateTime? SubmittedDateTime { get; set; }
        public DateTime? ApprovedDateTime { get; set; }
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
        public string SelfieReferenceId { get; set; }
        public string RejectReason { get; set; }
        public NationalityMasterData Nationality { get; set; }
        public string InvestorType { get; set; }
        public string AccreditedInvestorType { get; set; }
        public RiskUpdateApprove RiskUpdateApprove { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
        public IdentityStatus AccreditedInvestorStatus { get; set; }
        public Passport Passport { get; set; }
        public NationalIdCard NationalIdCard { get; set; }
        public Address Address { get; set; }
        public OccupationInformation Occupation { get; set; }
        public FamilyInformation Family { get; set; }

        //public Fatca Fatca { get; set; }
        public Fatca Fatca { get; set; } = null;

        public SuitabilityTest SuitabilityTest { get; set; }
        public DateTime CreatedDateTime { get; set; }
        public DateTime LastUpdateDateTime { get; set; }
        public string LastUpdatedBy { get; set; }
        public bool IsAcceptedTermsAndConditions { get; set; }
        public DateTime AcceptedTermsAndConditionsDateTime { get; set; }
        public bool? Hr02 { get; set; }
        public bool? Hr08 { get; set; }
        public bool? SpouseHr02 { get; set; }
        public bool? SpouseHr08 { get; set; }

        public RiskLevel3 RiskLevel3 { get; set; }
        public IdentityVerification Dopa { get; set; }
        public IdentityVerification Led { get; set; }
        public IdentityVerification ComplyAdvantage { get; set; }
        public MatiVerification MatiVerification { get; set; }
        public bool IsInvestorUpdated { get; set; }
        public Investor Investor { get; set; }

        [DisplayName("IdentityThirdParties")]
        public IdentityThirdParty IdentityThirdParty { get; set; }
        public KnowledgeTest KnowledgeTest { get; set; }
        public KnowledgeTestQuestion KnowledgeTestQuestion { get; set; }
        public NewForeignerRegister NewForeignerRegister { get; set; }
        public PassportValidate PassportValidate { get; set; }
    }
}
