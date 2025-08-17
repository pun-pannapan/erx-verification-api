using System;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetPassportQuery
{
    public class GetPassportQueryResult
    {
        public string PassportNumber { get; set; }
        public DateTime? DateOfExpiry { get; set; }
        public string TitleId { get; set; }
        public string TitleDescription { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string ThaiTaxId { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string ImageUrl { get; set; }
        public bool IsMatiSuccess { get; set; }
        public bool IsOcrSuccess { get; set; }
    }
}
