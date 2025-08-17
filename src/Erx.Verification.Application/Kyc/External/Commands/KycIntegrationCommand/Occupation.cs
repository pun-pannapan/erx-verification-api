using Erx.Verification.Application.Kyc.Shared.Interfaces;

namespace Erx.Verification.Application.Kyc.External.Commands.KycIntegrationCommand
{
    public class Occupation : IOccupation
    {
        public string OccupationId { get; set; }
        public string OccupationDescription { get; set; }
        public string BusinessTypeId { get; set; }
        public string BusinessTypeDescription { get; set; }
        public string JobTitleId { get; set; }
        public string JobTitleDescription { get; set; }
        public string CompanyName { get; set; }
        public AddressInformation CompanyAddress { get; set; }
        public Income Income { get; set; }
        public string EducationLevelCode { get; set; }
    }
}
