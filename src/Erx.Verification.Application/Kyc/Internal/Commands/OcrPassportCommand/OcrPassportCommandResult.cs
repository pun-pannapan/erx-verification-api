using System;

namespace Erx.Verification.Application.Kyc.Internal.Commands.OcrPassportCommand
{
    public class OcrPassportCommandResult
    {
        public string ImageUrl { get; set; }
        public string PassportNumber { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public DateTime? DateOfExpiry { get; set; }
        public bool IsMatiSuccess { get; set; }
    }
}
