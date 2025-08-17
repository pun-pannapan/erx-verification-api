namespace Erx.Verification.Application.KycOps.Commands.CreateKycApplicationChangeRequestCommand
{
    public class GeneralInformationChangeRequest
    {
        public string TitleId { get; set; }
        public string TitleDescription { get; set; }
        public string FirstNameEnglish { get; set; }
        public string FirstNameThai { get; set; }
        public string MiddleNameEnglish { get; set; }
        public string MiddleNameThai { get; set; }
        public string LastNameEnglish { get; set; }
        public string LastNameThai { get; set; }
        public string EmailAddress { get; set; }
        public string DateOfBirth { get; set; }
        public string NationalityId { get; set; }
    }
}
