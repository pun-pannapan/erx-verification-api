namespace Erx.Verification.Domain.Models.Verification
{
    public class NewForeignerDocument : Document
    {
        public string Channel { get; set; }
        public string Token { get; set; }
        public string Title { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Nationality { get; set; }
        public string Country { get; set; }
        public string PersonalNumber { get; set; }
        public string Gender { get; set; }
        public string DateOfBirth { get; set; }
        public string PlaceOfBirth { get; set; }
        public string DocumentCode { get; set; }
        public string PassportNumber { get; set; }
        public string IssuingState { get; set; }
        public string DateOfIssue { get; set; }
        public string DateOfExpiry { get; set; }
        public string Mrz { get; set; }
    }
}
