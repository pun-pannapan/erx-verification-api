using Erx.Verification.Domain.Attributes;
using Erx.Verification.Domain.Models.Verification.Kyc;
using System.ComponentModel;
using System.Text.Json.Serialization;

namespace Erx.Verification.Domain.Models.Exchange
{
    [ContainerName("investors-v2")]
    public class InvestorV2 : IBaseModel
    {
        public string Id { get; set; }
        public string OktaId { get; set; }

        [Newtonsoft.Json.JsonProperty("nameEN")]
        [JsonPropertyName("nameEN")]
        public string NameEn { get; set; }

        [Newtonsoft.Json.JsonProperty("nameTH")]
        [JsonPropertyName("nameTH")]
        public string NameTh { get; set; }
        public string PrimaryEmailAddress { get; set; }
        public object PrimaryMobilePhoneNumber { get; set; }
        public object PrimaryIdentificationNumber { get; set; }
        public object PrimaryIdentificationIssuingCountry { get; set; }
        public object PrimaryIdentificationType { get; set; }
        public object PrimaryBankAccountName { get; set; }
        public object Nationality { get; set; }
        public object DateOfBirth { get; set; }
        public object CorporateTaxId { get; set; }
        public object BusinessRegistrationId { get; set; }
        public string CustomerCode { get; set; }
        public object CustomerType { get; set; }
        public object CustomerStatus { get; set; }
        public object ApexUserId { get; set; }
        public object ApexUsername { get; set; }
        public object ApexEmailAddress { get; set; }
        public object ApexEmailAddressVerified { get; set; }
        public object ApexUse2Fa { get; set; }
        public object ApexPrimaryAccountId { get; set; }
        public object ApexPrimaryAccountName { get; set; }
        public object ApexPrimaryAccountVerificationLevel { get; set; }
        public object ApexPrimaryAccountVerificationLevelUpdate { get; set; }
        public object ApexPrimaryAccountFrozen { get; set; }
        public object ApexPrimaryAccountLoyaltyProductId { get; set; }
        public object ApexPrimaryAccountLoyaltyEnabled { get; set; }
        public object ApexAccountIds { get; set; }
        public string AccountStatus { get; set; }
        public int AccountRiskLevel { get; set; }
        public int AccountCreatedDate { get; set; }
        public string AccountCreatedDateThailandFormatted { get; set; }
        public object AccountOpenedDate { get; set; }
        public object AccountOpenedDateThailandFormatted { get; set; }
        public object AccountRejectedDate { get; set; }
        public object AccountRejectedDateThailandFormatted { get; set; }
        public object AccountRejectedReason { get; set; }
        public object AccountClosedDate { get; set; }
        public object AccountClosedDateThailandFormatted { get; set; }
        public object AccountClosedReason { get; set; }
        public int AccountLastModifiedDate { get; set; }
        public string AccountLastModifiedDateThailandFormatted { get; set; }
        public object Occupation { get; set; }
        public object JobTitle { get; set; }
        public object BusinessType { get; set; }
        public object SuitabilityAssessmentScore { get; set; }
        public Suitabilityassessmentquestionanswerscores SuitabilityAssessmentQuestionAnswerScores { get; set; }
        public object ExtranetId { get; set; }
        public object ExtranetPartnerName { get; set; }
        public object Passport { get; set; }
        public object AdditionalIdentityVerificationDocument { get; set; }
        public Legal Legal { get; set; }
        public Signup SignUp { get; set; }
        public Basicinformation BasicInformation { get; set; }
        public Basicidentityverification BasicIdentityVerification { get; set; }
        public Riskassessment RiskAssessment { get; set; }
        public Advancedidentityverification AdvancedIdentityVerification { get; set; }
        public Flags Flags { get; set; }

        [DisplayName("IdentityThirdParties")]
        public IdentityThirdParty IdentityThirdParty { get; set; }
        public KnowledgeTest KnowledgeTest { get; set; }

    }

    public class Suitabilityassessmentquestionanswerscores
    {
        public Question1 Question1 { get; set; }
        public Question2 Question2 { get; set; }
        public Question3 Question3 { get; set; }
        public Question4 Question4 { get; set; }
        public Question5 Question5 { get; set; }
        public Question6 Question6 { get; set; }
        public Question7 Question7 { get; set; }
        public Question8 Question8 { get; set; }
        public Question9 Question9 { get; set; }
        public Question10 Question10 { get; set; }
        public Question11 Question11 { get; set; }
        public Question12 Question12 { get; set; }
        public Question13 Question13 { get; set; }
        public Question14 Question14 { get; set; }
    }

    public class Question1
    {
        public object QuestionText { get; set; }
        public object AnswerText { get; set; }
        public object AnswerScore { get; set; }
    }

    public class Question2
    {
        public object QuestionText { get; set; }
        public object AnswerText { get; set; }
        public object AnswerScore { get; set; }
    }

    public class Question3
    {
        public object QuestionText { get; set; }
        public object AnswerText { get; set; }
        public object AnswerScore { get; set; }
    }

    public class Question4
    {
        public object QuestionText { get; set; }
        public object AnswerText { get; set; }
        public object AnswerScore { get; set; }
    }

    public class Question5
    {
        public object QuestionText { get; set; }
        public object AnswerText { get; set; }
        public object AnswerScore { get; set; }
    }

    public class Question6
    {
        public object QuestionText { get; set; }
        public object AnswerText { get; set; }
        public object AnswerScore { get; set; }
    }

    public class Question7
    {
        public object QuestionText { get; set; }
        public object AnswerText { get; set; }
        public object AnswerScore { get; set; }
    }

    public class Question8
    {
        public object QuestionText { get; set; }
        public object AnswerText { get; set; }
        public object AnswerScore { get; set; }
    }

    public class Question9
    {
        public object QuestionText { get; set; }
        public object AnswerText { get; set; }
        public object AnswerScore { get; set; }
    }

    public class Question10
    {
        public object QuestionText { get; set; }
        public object AnswerText { get; set; }
        public object AnswerScore { get; set; }
    }

    public class Question11
    {
        public object QuestionText { get; set; }
        public object AnswerText { get; set; }
        public object AnswerScore { get; set; }
    }

    public class Question12
    {
        public object QuestionText { get; set; }
        public object AnswerText { get; set; }
        public object AnswerScore { get; set; }
    }

    public class Question13
    {
        public object QuestionText { get; set; }
        public object AnswerText { get; set; }
        public object AnswerScore { get; set; }
    }

    public class Question14
    {
        public object QuestionText { get; set; }
        public object AnswerText { get; set; }
        public object AnswerScore { get; set; }
    }

    public class Legal
    {
        public Details Details { get; set; }
        public object Remarks { get; set; }
        public string StateOfProgress { get; set; }
        public string StateOfProgressPrefix { get; set; }
        public string StateOfProgressSansPrefix { get; set; }
        public long? CompletedDate { get; set; }
        public string CompletedDateThailandFormatted { get; set; }
    }

    public class Details
    {
        public Acceptedtermsandconditions AcceptedTermsAndConditions { get; set; }
    }

    public class Acceptedtermsandconditions
    {
        public string StateOfProgress { get; set; }
        public string StateOfProgressPrefix { get; set; }
        public string StateOfProgressSansPrefix { get; set; }
        public long? CompletedDate { get; set; }
        public string CompletedDateThailandFormatted { get; set; }
    }

    public class Signup
    {
        public Details1 Details { get; set; }
        public object Remarks { get; set; }
        public string StateOfProgress { get; set; }
        public string StateOfProgressPrefix { get; set; }
        public string StateOfProgressSansPrefix { get; set; }
        public object CompletedDate { get; set; }
        public object CompletedDateThailandFormatted { get; set; }
    }

    public class Details1
    {
        public Registeredemailaddress RegisteredEmailAddress { get; set; }
        public Registeredmobilephonenumber RegisteredMobilePhoneNumber { get; set; }
    }

    public class Registeredemailaddress
    {
        public string StateOfProgress { get; set; }
        public string StateOfProgressPrefix { get; set; }
        public string StateOfProgressSansPrefix { get; set; }
        public long? CompletedDate { get; set; }
        public string CompletedDateThailandFormatted { get; set; }
    }

    public class Registeredmobilephonenumber
    {
        public string StateOfProgress { get; set; }
        public string StateOfProgressPrefix { get; set; }
        public string StateOfProgressSansPrefix { get; set; }
        public object CompletedDate { get; set; }
        public object CompletedDateThailandFormatted { get; set; }
    }

    public class Basicinformation
    {
        public Details2 Details { get; set; }
        public object Remarks { get; set; }
        public string StateOfProgress { get; set; }
        public string StateOfProgressPrefix { get; set; }
        public string StateOfProgressSansPrefix { get; set; }
        public object CompletedDate { get; set; }
        public object CompletedDateThailandFormatted { get; set; }
    }

    public class Details2
    {
        public Submitnationality SubmitNationality { get; set; }
        public Submitoccupation SubmitOccupation { get; set; }
        public Submitidentification SubmitIdentification { get; set; }
        public Submitfatcaquestions SubmitFatcaQuestions { get; set; }
        public Submitsuitabilityassessment SubmitSuitabilityAssessment { get; set; }
    }

    public class Submitnationality
    {
        public string StateOfProgress { get; set; }
        public string StateOfProgressPrefix { get; set; }
        public string StateOfProgressSansPrefix { get; set; }
        public object CompletedDate { get; set; }
        public object CompletedDateThailandFormatted { get; set; }
    }

    public class Submitoccupation
    {
        public string StateOfProgress { get; set; }
        public string StateOfProgressPrefix { get; set; }
        public string StateOfProgressSansPrefix { get; set; }
        public object CompletedDate { get; set; }
        public object CompletedDateThailandFormatted { get; set; }
    }

    public class Submitidentification
    {
        public string StateOfProgress { get; set; }
        public string StateOfProgressPrefix { get; set; }
        public string StateOfProgressSansPrefix { get; set; }
        public object CompletedDate { get; set; }
        public object CompletedDateThailandFormatted { get; set; }
    }

    public class Submitfatcaquestions
    {
        public string StateOfProgress { get; set; }
        public string StateOfProgressPrefix { get; set; }
        public string StateOfProgressSansPrefix { get; set; }
        public object CompletedDate { get; set; }
        public object CompletedDateThailandFormatted { get; set; }
    }

    public class Submitsuitabilityassessment
    {
        public string StateOfProgress { get; set; }
        public string StateOfProgressPrefix { get; set; }
        public string StateOfProgressSansPrefix { get; set; }
        public object CompletedDate { get; set; }
        public object CompletedDateThailandFormatted { get; set; }
    }

    public class Basicidentityverification
    {
        public Details3 Details { get; set; }
        public object Remarks { get; set; }
        public string StateOfProgress { get; set; }
        public string StateOfProgressPrefix { get; set; }
        public string StateOfProgressSansPrefix { get; set; }
        public object CompletedDate { get; set; }
        public object CompletedDateThailandFormatted { get; set; }
    }

    public class Details3
    {
        public Complyadvantage ComplyAdvantage { get; set; }
        public Departmentofprovincialadministration DepartmentOfProvincialAdministration { get; set; }
        public Legalexecutiondepartment LegalExecutionDepartment { get; set; }
        public Antimoneylaunderingoffice AntiMoneyLaunderingOffice { get; set; }
        public Mati Mati { get; set; }
    }

    public class Complyadvantage
    {
        public string StateOfProgress { get; set; }
        public string StateOfProgressPrefix { get; set; }
        public string StateOfProgressSansPrefix { get; set; }
        public object CompletedDate { get; set; }
        public object CompletedDateThailandFormatted { get; set; }
    }

    public class Departmentofprovincialadministration
    {
        public string StateOfProgress { get; set; }
        public string StateOfProgressPrefix { get; set; }
        public string StateOfProgressSansPrefix { get; set; }
        public object CompletedDate { get; set; }
        public object CompletedDateThailandFormatted { get; set; }
    }

    public class Legalexecutiondepartment
    {
        public string StateOfProgress { get; set; }
        public string StateOfProgressPrefix { get; set; }
        public string StateOfProgressSansPrefix { get; set; }
        public object CompletedDate { get; set; }
        public object CompletedDateThailandFormatted { get; set; }
    }

    public class Antimoneylaunderingoffice
    {
        public string StateOfProgress { get; set; }
        public string StateOfProgressPrefix { get; set; }
        public string StateOfProgressSansPrefix { get; set; }
        public object CompletedDate { get; set; }
        public object CompletedDateThailandFormatted { get; set; }
    }

    public class Mati
    {
        public string StateOfProgress { get; set; }
        public string StateOfProgressPrefix { get; set; }
        public string StateOfProgressSansPrefix { get; set; }
        public object CompletedDate { get; set; }
        public object CompletedDateThailandFormatted { get; set; }
    }

    public class Riskassessment
    {
        public Details4 Details { get; set; }
        public object Remarks { get; set; }
        public string StateOfProgress { get; set; }
        public string StateOfProgressPrefix { get; set; }
        public string StateOfProgressSansPrefix { get; set; }
        public object CompletedDate { get; set; }
        public object CompletedDateThailandFormatted { get; set; }
    }

    public class Details4
    {
        public Approver1 Approver1 { get; set; }
        public Approver2 Approver2 { get; set; }
    }

    public class Approver1
    {
        public string StateOfProgress { get; set; }
        public string StateOfProgressPrefix { get; set; }
        public string StateOfProgressSansPrefix { get; set; }
        public object CompletedDate { get; set; }
        public object CompletedDateThailandFormatted { get; set; }
    }

    public class Approver2
    {
        public string StateOfProgress { get; set; }
        public string StateOfProgressPrefix { get; set; }
        public string StateOfProgressSansPrefix { get; set; }
        public object CompletedDate { get; set; }
        public object CompletedDateThailandFormatted { get; set; }
    }

    public class Advancedidentityverification
    {
        public Details5 Details { get; set; }
        public object Remarks { get; set; }
        public string StateOfProgress { get; set; }
        public string StateOfProgressPrefix { get; set; }
        public string StateOfProgressSansPrefix { get; set; }
        public object CompletedDate { get; set; }
        public object CompletedDateThailandFormatted { get; set; }
    }

    public class Details5
    {
        public Submitbiometricpassport SubmitBiometricPassport { get; set; }
        public Submitadditionalidentityverificationdocument SubmitAdditionalIdentityVerificationDocument { get; set; }
    }

    public class Submitbiometricpassport
    {
        public string StateOfProgress { get; set; }
        public string StateOfProgressPrefix { get; set; }
        public string StateOfProgressSansPrefix { get; set; }
        public object CompletedDate { get; set; }
        public object CompletedDateThailandFormatted { get; set; }
    }

    public class Submitadditionalidentityverificationdocument
    {
        public string StateOfProgress { get; set; }
        public string StateOfProgressPrefix { get; set; }
        public string StateOfProgressSansPrefix { get; set; }
        public object CompletedDate { get; set; }
        public object CompletedDateThailandFormatted { get; set; }
    }

    public class Flags
    {
        public bool IsAccountStatusActive { get; set; }
        public bool IsAccountStatusPending { get; set; }
        public bool IsAccountStatusRejected { get; set; }
        public bool IsAccountStatusClosed { get; set; }
        public bool IsAccountStatusUnknown { get; set; }
        public bool IsAccountRiskLevel3 { get; set; }
        public bool IsCorporate { get; set; }
        public bool IsLegalCompleted { get; set; }
        public bool IsSignUpCompleted { get; set; }
        public bool IsBasicInformationCompleted { get; set; }
        public bool IsBasicIdentityVerificationCompleted { get; set; }
        public bool IsRiskAssessmentCompleted { get; set; }
        public bool IsAdvancedIdentityVerificationCompleted { get; set; }
        public bool IsPendingHighRiskVerify { get; set; }
        public bool IsAccountPendingOver14Days { get; set; }
        public bool IsAccountOpened { get; set; }
        public bool HasExtranetId { get; set; }
        public bool HasVerifiedBankAccount { get; set; }
        public bool IntegrityApexEmailAddress { get; set; }
        public bool IntegrityApexEmailAddressVerified { get; set; }
        public bool IntegrityApexUserName { get; set; }
        public bool IntegrityApexPrimaryAccountName { get; set; }
        public bool IntegrityApexPrimaryAccountVerificationLevel { get; set; }
        public bool IntegrityApexMultipleAccountIds { get; set; }
    }
}
