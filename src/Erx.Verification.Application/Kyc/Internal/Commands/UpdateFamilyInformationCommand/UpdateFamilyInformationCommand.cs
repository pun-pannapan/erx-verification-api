using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.Kyc.Shared.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UpdateFamilyInformationCommand
{
    public class UpdateFamilyInformationCommand :
        UpdateKycApplicationRequest,
        IOccupation,
        IPepRelationship,
        IRequest<UpdateFamilyInformationCommandResult>
    {
        public bool IsMarried { get; set; }

        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }

        public bool IsRisk3Occupation { get; set; }
        public string OccupationId { get; set; }
        public string OccupationDescription { get; set; }
        public string BusinessTypeId { get; set; }
        public string BusinessTypeDescription { get; set; }
        public string JobTitleId { get; set; }
        public string JobTitleDescription { get; set; }
        public string CompanyName { get; set; }

        public bool IsPep { get; set; }
        public string RelationshipId { get; set; }
        public string RelationshipDescription { get; set; }
        public string Name { get; set; }

        public bool IsAml { get; set; }
        public string AmlDescription { get; set; }
        public string AmlYear { get; set; }

        public bool IsUltimateBeneficialOwner { get; set; }
    }

    internal class UpdateFamilyInformationCommandHandler : IRequestHandler<UpdateFamilyInformationCommand, UpdateFamilyInformationCommandResult>
    {
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> _masterDataRepository;
        private readonly IMediator _mediator;

        public UpdateFamilyInformationCommandHandler(
            IVerificationRepository<KycApplication> repository,
            IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> masterDataRepository,
            IMediator mediator)
        {
            _repository = repository;
            _masterDataRepository = masterDataRepository;
            _mediator = mediator;
        }

        public async Task<UpdateFamilyInformationCommandResult> Handle(UpdateFamilyInformationCommand request, CancellationToken cancellationToken)
        {
            var application = await _repository.GetEntityByIdAsync(request.ApplicationId, skipCache: true);
            application.Family = new FamilyInformation
            {
                Aml = new Aml
                {
                    IsAml = request.IsAml,
                    Description = request.AmlDescription,
                    Year = request.AmlYear
                },
                Pep = new Pep
                {
                    IsPep = request.IsPep,
                    Name = request.Name,
                    Relationship = await _masterDataRepository.GetEntityWithDescriptionAsync(
                        request.RelationshipId,
                        MasterDataType.PepRelationship,
                        request.RelationshipDescription)
                },
                IsMarried = request.IsMarried,
                Spouse = request.IsMarried ? new Spouse
                {
                    Occupation = await _masterDataRepository.GetEntityWithDescriptionAsync(
                        request.OccupationId,
                        MasterDataType.Occupation,
                        request.OccupationDescription),
                    BusinessType = await _masterDataRepository.GetEntityWithDescriptionAsync(
                        request.BusinessTypeId,
                        MasterDataType.BusinessType,
                        request.BusinessTypeDescription),
                    JobTitle = await _masterDataRepository.GetEntityWithDescriptionAsync(
                        request.JobTitleId,
                        MasterDataType.JobTitle,
                        request.JobTitleDescription),
                    CompanyName = request.CompanyName,
                    FirstName = request.FirstName,
                    MiddleName = request.MiddleName,
                    LastName = request.LastName,
                    IsRisk3Occupation = request.IsRisk3Occupation
                } : default,
                IsUltimateBeneficialOwner = request.IsUltimateBeneficialOwner
            };

            await _mediator.Send(new UpdateKycApplicationCommand.UpdateKycApplicationCommand
            {
                Application = application,
                NextState = request.NextState
            }, cancellationToken);

            return new UpdateFamilyInformationCommandResult();
        }
    }
}
