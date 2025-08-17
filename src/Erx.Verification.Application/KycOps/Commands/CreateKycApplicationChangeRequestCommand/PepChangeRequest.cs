using Erx.Verification.Application.Kyc.Shared.Interfaces;

namespace Erx.Verification.Application.KycOps.Commands.CreateKycApplicationChangeRequestCommand
{
    public class PepChangeRequest : IPepRelationship
    {
        public bool? IsPep { get; set; }
        public string RelationshipId { get; set; }
        public string RelationshipDescription { get; set; }
        public string Name { get; set; }
    }
}
