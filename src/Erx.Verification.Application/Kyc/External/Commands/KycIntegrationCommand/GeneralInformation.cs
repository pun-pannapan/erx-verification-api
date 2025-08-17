namespace Erx.Verification.Application.Kyc.External.Commands.KycIntegrationCommand
{
    public class GeneralInformation
    {
        public string NationalityCode { get; set; }
        public string TitleCode { get; set; }
        public string TitleDescription { get; set; }
        public string FirstNameEnglish { get; set; }
        public string FirstNameThai { get; set; }
        public string MiddleNameEnglish { get; set; }
        public string MiddleNameThai { get; set; }
        public string LastNameEnglish { get; set; }
        public string LastNameThai { get; set; }
        public string EmailAddress { get; set; }
        public string DateOfBirth { get; set; }
    }
}
