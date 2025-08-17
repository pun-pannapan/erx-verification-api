using System;

namespace Erx.Verification.Domain.DataTransferObjects
{
    public class IdentityCheckRequest
    {
        public string FirstNameEnglish { get; set; }
        public string MiddleNameEnglish { get; set; }
        public string LastNameEnglish { get; set; }
        public string FirstNameThai { get; set; }
        public string MiddleNameThai { get; set; }
        public string LastNameThai { get; set; }
        public string ThailandNationalIdCardId { get; set; }
        public string LaserId { get; set; }
        public string PassportNumber { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string InvestorId { get; set; }
    }
}
