using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.Kyc.Shared.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.Kyc;
using Erx.Verification.Domain.Models.Verification.MasterData;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;
using Address = Erx.Verification.Application.Kyc.Shared.Models.Address;
using AddressInformation = Erx.Verification.Domain.Models.Verification.Kyc.AddressInformation;
using ForeignAddress = Erx.Verification.Domain.Models.Verification.Kyc.ForeignAddress;
using ThailandAddress = Erx.Verification.Domain.Models.Verification.Kyc.ThailandAddress;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UpdateOccupationCommand
{
    public class UpdateOccupationCommand :
        UpdateKycApplicationRequest,
        IOccupation,
        ISourceOfIncome,
        IRequest<UpdateOccupationCommandResult>
    {
        public string OccupationId { get; set; }
        public string OccupationDescription { get; set; }
        public string BusinessTypeId { get; set; }
        public string BusinessTypeDescription { get; set; }
        public string JobTitleId { get; set; }
        public string JobTitleDescription { get; set; }
        public Address CompanyAddress { get; set; }
        public string IncomeRangeId { get; set; }
        public string SourceOfIncomeId { get; set; }
        public string SourceOfIncomeDescription { get; set; }
        public string SourceOfIncomeCountryId { get; set; }
        public string CompanyName { get; set; }
        public string InvestmentObjectiveId { get; set; }
        public string InvestmentObjectiveDescription { get; set; }
    }

    internal class UpdateOccupationCommandHandler : IRequestHandler<UpdateOccupationCommand, UpdateOccupationCommandResult>
    {
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> _masterDataRepository;
        private readonly IMasterDataRepository<CountryMasterData> _countryRepository;
        private readonly IMasterDataRepository<SubDistrictMasterData> _subDistrictRepository;
        private readonly IMediator _mediator;

        public UpdateOccupationCommandHandler(
            IVerificationRepository<KycApplication> repository,
            IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> masterDataRepository,
            IMasterDataRepository<CountryMasterData> countryRepository,
            IMasterDataRepository<SubDistrictMasterData> subDistrictRepository,
            IMediator mediator)
        {
            _repository = repository;
            _masterDataRepository = masterDataRepository;
            _countryRepository = countryRepository;
            _subDistrictRepository = subDistrictRepository;
            _mediator = mediator;
        }

        public async Task<UpdateOccupationCommandResult> Handle(UpdateOccupationCommand request, CancellationToken cancellationToken)
        {
            var application = await _repository.GetEntityByIdAsync(request.ApplicationId, skipCache: true);
            application.Occupation = new OccupationInformation
            {
                CompanyAddress = await CreateAddressInformation(request.CompanyAddress),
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
                InvestmentObjective = await _masterDataRepository.GetEntityWithDescriptionAsync(
                    request.InvestmentObjectiveId,
                    MasterDataType.InvestmentObjective,
                    request.InvestmentObjectiveDescription),
                CompanyName = request.CompanyName,
                EducationLevel = await _masterDataRepository.GetEntityByIdAsync("e67b78ec01044d51b26fc2db9dc5c2c2", MasterDataType.EducationLevel),
                IncomeInformation = new IncomeInformation
                {
                    Country = await _countryRepository.GetEntityByIdAsync(
                        request.SourceOfIncomeCountryId,
                        MasterDataType.Country),
                    IncomeRange = await _masterDataRepository.GetEntityByIdAsync(request.IncomeRangeId,
                        MasterDataType.IncomeRange.ToString()),
                    SourceOfIncome = await _masterDataRepository.GetEntityWithDescriptionAsync(
                        request.SourceOfIncomeId,
                        MasterDataType.SourceOfIncome,
                        request.SourceOfIncomeDescription)
                }
            };

            await _mediator.Send(new UpdateKycApplicationCommand.UpdateKycApplicationCommand
            {
                Application = application,
                NextState = request.NextState
            }, cancellationToken);
            return new UpdateOccupationCommandResult();
        }

        private static bool IsThaiInvestor(Domain.Models.Verification.MasterData.MasterData model) =>
            string.Equals(model.English, "Thailand", StringComparison.InvariantCultureIgnoreCase) ||
            string.Equals(model.English, "Thai", StringComparison.InvariantCultureIgnoreCase);

        private async Task<AddressInformation> CreateAddressInformation(Address address)
        {
            if (address is null) return default;
            var result = new AddressInformation
            {
                Country = await _countryRepository.GetEntityByIdAsync(address.CountryId, nameof(MasterDataType.Country))
            };

            if (IsThaiInvestor(result.Country))
            {
                result.ThailandAddress = new ThailandAddress
                {
                    AddressNumber = address.AddressNumber,
                    Address1 = address.Address1,
                    Address2 = address.Address2,
                    Province = await _masterDataRepository.GetEntityByIdAsync(address.ProvinceId, MasterDataType.Province),
                    District = await _masterDataRepository.GetEntityByIdAsync(address.DistrictId, MasterDataType.District),
                    SubDistrict = await _subDistrictRepository.GetEntityByIdAsync(address.SubDistrictId, MasterDataType.SubDistrict)
                };
                return result;
            }

            result.ForeignAddress = new ForeignAddress
            {
                AddressNumber = address.AddressNumber,
                Address2 = address.Address2,
                Address1 = address.Address1,
                PostalCode = address.PostalCode,
                City = address.City,
                State = address.StateProvince
            };

            return result;
        }
    }
}
