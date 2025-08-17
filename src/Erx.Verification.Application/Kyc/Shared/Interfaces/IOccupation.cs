namespace Erx.Verification.Application.Kyc.Shared.Interfaces
{
    public interface IOccupation
    {
        string OccupationId { get; set; }
        string OccupationDescription { get; set; }
        string BusinessTypeId { get; set; }
        string BusinessTypeDescription { get; set; }
        string JobTitleId { get; set; }
        string JobTitleDescription { get; set; }
        string CompanyName { get; set; }
    }
}
