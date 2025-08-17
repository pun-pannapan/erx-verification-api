using System;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetNationalIdCardFrontQuery
{
    public class GetNationalIdCardFrontQueryResult
    {
        public string ImageUrl { get; set; }
        public string IdCardNumber { get; set; }
        public string FirstNameEnglish { get; set; }
        public string MiddleNameEnglish { get; set; }
        public string LastNameEnglish { get; set; }
        public string FirstNameThai { get; set; }
        public string MiddleNameThai { get; set; }
        public string LastNameThai { get; set; }
        public string TitleId { get; set; }
        public string TitleDescription { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public DateTime? DateOfExpiry { get; set; }
        public bool IsMatiSuccess { get; set; }
        public bool IsOcrSuccess { get; set; }
    }
}
