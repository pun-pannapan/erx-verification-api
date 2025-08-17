using Erx.Verification.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Erx.Verification.Application.Investors.Queries.GetMonthlyAccountOpeningReportQuery
{
    public class GetMonthlyAccountOpeningReportQueryResult
    {
        public int No { get; set; }
        public string InvestorId { get; set; }
        public string FullName { get; set; }
        public string IdOrPassportNumber { get; set; }
        public string Email { get; set; }
        public string MobilePhone { get; set; }
        public int Age { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Occupation { get; set; }
        public string BusinessType { get; set; }
        public string JobTitle { get; set; }
        public string MaritalStatus { get; set; }
        public string SpouseFullName { get; set; }
        public string CountryOfResidence { get; set; }
        public string Nationality { get; set; }
        public DateTime AccountOpenedDate { get; set; }
        public bool AutoApprove { get; set; }
        public string ApprovedBy { get; set; }
        public DateTime SuitabilityTestDate { get; set; }
        public string CompanyName { get; set; }
        public string CurrentAddress { get; set; }
        public string BusinessAddress { get; set; }
        public string HouseRegistrationAddress { get; set; }
        public int SuitabilityTestScore { get; set; }
        public int RiskLevel { get; set; }
        public List<string> Risk3Reason { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
        public IdentityStatus DopaStatus { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
        public IdentityStatus ComplyAdvantageStatus { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
        public IdentityStatus LedStatus { get; set; }
    }
}
