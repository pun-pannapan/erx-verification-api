using System;

namespace Erx.Verification.Application.Kyc.Internal.Commands.OcrThailandIdCardFrontCommand
{
    public class OcrThailandIdCardFrontCommandResult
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
        public DateTime? DateOfBirth { get; set; }
        public DateTime? DateOfExpiry { get; set; }
        public bool IsMatiSuccess { get; set; }
    }
}
