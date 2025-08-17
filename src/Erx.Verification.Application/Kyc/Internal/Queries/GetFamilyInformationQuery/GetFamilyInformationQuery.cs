using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetFamilyInformationQuery
{
    public class GetFamilyInformationQuery : KycApplicationRequest, IRequest<GetFamilyInformationQueryResult>
    {
    }

    internal class GetFamilyInformationQueryHandler : IRequestHandler<GetFamilyInformationQuery, GetFamilyInformationQueryResult>
    {
        private readonly IVerificationRepository<KycApplication> _repository;

        public GetFamilyInformationQueryHandler(IVerificationRepository<KycApplication> repository)
        {
            _repository = repository;
        }

        public async Task<GetFamilyInformationQueryResult> Handle(GetFamilyInformationQuery request, CancellationToken cancellationToken)
        {
            var result = new GetFamilyInformationQueryResult();
            var application = await _repository.GetEntityByIdAsync(request.ApplicationId);
            var family = application.Family;
            bool? maritalStatus = null;

            if(application.IdentityThirdParty?.Ndid?.CustomerInfo != null)
            {
                var ndid = application.IdentityThirdParty.Ndid;
                if (ndid.CustomerInfo.CustomerContact != null)
                {
                    var customerContact = ndid.CustomerInfo.CustomerContact;
                    if (customerContact.MaritalStatus.Equals("S"))
                        maritalStatus = false;
                    if (customerContact.MaritalStatus.Equals("M"))
                        maritalStatus = true;
                }
            }
          
            if (family is null)
            {
                result = new GetFamilyInformationQueryResult
                {
                    IsMarried = maritalStatus,
                };

                return result;
            }

            result = new GetFamilyInformationQueryResult
            {
                IsRisk3Occupation = family.Spouse?.IsRisk3Occupation,
                OccupationDescription = family.Spouse?.Occupation?.Description,
                OccupationId = family.Spouse?.Occupation?.Id,
                BusinessTypeDescription = family.Spouse?.BusinessType?.Description,
                BusinessTypeId = family.Spouse?.BusinessType?.Id,
                JobTitleDescription = family.Spouse?.JobTitle?.Description,
                JobTitleId = family.Spouse?.JobTitle?.Id,
                CompanyName = family.Spouse?.CompanyName,

                Name = family.Pep?.Name,
                IsPep = family.Pep?.IsPep,
                RelationshipId = family.Pep?.Relationship?.Id,
                RelationshipDescription = family.Pep?.Relationship?.Description,

                AmlDescription = family.Aml?.Description,
                AmlYear = family.Aml?.Year,
                IsAml = family.Aml?.IsAml,

                IsMarried = family?.IsMarried ?? maritalStatus,
                FirstName = family.Spouse?.FirstName,
                MiddleName = family.Spouse?.MiddleName,
                LastName = family.Spouse?.LastName,

                IsUltimateBeneficialOwner = family.IsUltimateBeneficialOwner
            };
            return result;
        }
    }
}
