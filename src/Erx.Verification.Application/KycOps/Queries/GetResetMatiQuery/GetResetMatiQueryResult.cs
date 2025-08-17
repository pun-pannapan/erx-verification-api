using Erx.Verification.Domain.DataTransferObjects;

namespace Erx.Verification.Application.KycOps.Queries.GetResetMatiQuery
{
    public class GetResetMatiQueryResult
    {
        public string ApplicationId { get; set; }
        public ResetMatiFile FrontImageFile { get; set; }
        public ResetMatiFile BackImageFile { get; set; }
        public ResetMatiFile SelfieVideoFile { get; set; }
        public ResetMatiFile PassportFile { get; set; }
    }
}
