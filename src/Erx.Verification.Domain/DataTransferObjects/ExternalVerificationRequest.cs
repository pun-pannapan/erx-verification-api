using System;

namespace Erx.Verification.Domain.DataTransferObjects
{
    public class ExternalVerificationRequest
    {
        public string ApplicationId { get; set; }
        public string NationalIdCardNumber { get; init; }
        public string FirstName { get; init; }
        public string MiddleName { get; set; }
        public string LastName { get; init; }
        public DateTime? DateOfBirth { get; init; }
        public string LaserId { get; init; }
        public string PassportNo { get; set; }
    }
}
