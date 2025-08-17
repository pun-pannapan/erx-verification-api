using Erx.Verification.Domain.Attributes;
using Erx.Verification.Domain.Models.Verification.Kyc;

namespace Erx.Verification.Domain.Models.Exchange
{
    [ContainerName("investors")]
    public class Investor : ERX.Axis.Data.Entities.Investor, IBaseModel
    {
        public new string Id { get; set; }
        public IdentityThirdParty identityThirdParty { get; set; }
    }
}
