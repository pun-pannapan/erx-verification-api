using System;

namespace Erx.Verification.Domain.Models.Verification
{
    public class Passport : Document
    {
        public string Nationality { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string PlaceOfBirth { get; set; }
        public string DocumentCode { get; set; }
        public string PassportNumber { get; set; }
        public string IssuingState { get; set; }
        public DateTime? DateOfIssue { get; set; }
        public DateTime DateOfExpiry { get; set; }
        public string Mrz { get; set; }
        public string Gender { get; set; }
        public string LastName { get; set; }
        public string Title { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string PersonalNumber { get; set; }
        public string Country { get; set; }
    }
}
