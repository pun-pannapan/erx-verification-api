using Erx.Verification.Domain.DataTransferObjects;
using Erx.Verification.Domain.Models.Verification.MasterData;
using System;

namespace Erx.Verification.Domain.Models.Verification.Kyc
{
    public class Passport
    {
        public CountryMasterData Country { get; set; }
        public string PassportNumber { get; set; }
        public MasterDataWithDescription Title { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public DateTime ExpiryDate { get; set; }
        public string ImageReferenceId { get; set; }
        public OcrPassportResult Ocr { get; set; }
        public string ThaiTaxId { get; set; }
    }
}
