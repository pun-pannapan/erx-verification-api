using Erx.Verification.Domain.DataTransferObjects;
using System;

namespace Erx.Verification.Domain.Models.Verification.Kyc
{
    public class NationalIdCard
    {
        public DateTime? DateOfBirth { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string FirstNameEnglish { get; set; }
        public string MiddleNameEnglish { get; set; }
        public string LastNameEnglish { get; set; }
        public string FirstNameThai { get; set; }
        public string MiddleNameThai { get; set; }
        public string LastNameThai { get; set; }
        public string IdCardNumber { get; set; }
        public string LaserId { get; set; }
        public string FrontImageReferenceId { get; set; }
        public string BackImageReferenceId { get; set; }
        public MasterDataWithDescription Title { get; set; }
        public OcrThailandIdCardFrontResult OcrFront { get; set; }
        public OcrThailandIdCardBackResult OcrBack { get; set; }
    }
}
