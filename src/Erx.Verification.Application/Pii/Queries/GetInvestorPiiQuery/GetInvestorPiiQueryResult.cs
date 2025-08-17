using ERX.Axis.Data;
using System.Text.Json.Serialization;

namespace Erx.Verification.Application.Pii.Queries.GetInvestorPiiQuery
{
    public class GetInvestorPiiQueryResult
    {
        public string Id { get; set; }
        public bool IsSuccess { get; set; }
        public string ErrorMessage { get; set; }
        public string NameEnglish { get; set; }
        public string NameThai { get; set; }
        public string IdentificationNumber { get; set; }
        public string PassportNumber { get; set; }
        public string Nationality { get; set; }
        public string IdCardAddress { get; set; }
        public string CurrentAddress { get; set; }
        public string PrimaryEmail { get; set; }
        public string TelephoneNumber { get; set; }
        public string BankAccountNumber { get; set; }
        public string BankName { get; set; }
        public string BankBranchName { get; set; }
        public string BankBranchCode { get; set; }
        public string SwiftCode { get; set; }
        public string BankAddress { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public RevenueSharingMethod? RevenueSharingMethod { get; set; }
    }
}
