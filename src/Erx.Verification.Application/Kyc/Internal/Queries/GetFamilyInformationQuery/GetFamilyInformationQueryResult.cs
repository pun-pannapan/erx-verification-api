namespace Erx.Verification.Application.Kyc.Internal.Queries.GetFamilyInformationQuery
{
    internal class GetFamilyInformationQueryResult
    {
        public bool? IsMarried { get; set; }

        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }

        public bool? IsRisk3Occupation { get; set; }
        public string OccupationId { get; set; }
        public string OccupationDescription { get; set; }
        public string BusinessTypeId { get; set; }
        public string BusinessTypeDescription { get; set; }
        public string JobTitleId { get; set; }
        public string JobTitleDescription { get; set; }
        public string CompanyName { get; set; }

        public bool? IsPep { get; set; }
        public string Name { get; set; }
        public string RelationshipId { get; set; }
        public string RelationshipDescription { get; set; }

        public bool? IsAml { get; set; }
        public string AmlDescription { get; set; }
        public string AmlYear { get; set; }

        public bool IsUltimateBeneficialOwner { get; set; }
    }
}
