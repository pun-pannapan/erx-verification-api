namespace Erx.Verification.Application.Kyc.Shared.Interfaces
{
    public interface IPepRelationship
    {
        string RelationshipId { get; set; }
        string RelationshipDescription { get; set; }
        string Name { get; set; }
    }
}
