using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.Kyc;
using Erx.Verification.Domain.Models.Verification.MasterData;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;
using Address = Erx.Verification.Application.Kyc.Shared.Models.Address;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UpdateAddressCommand
{
    public class UpdateAddressCommand : UpdateKycApplicationRequest, IRequest<UpdateAddressCommandResult>
    {
        public Address HouseRegisteredAddress { get; set; }
        public Address CurrentAddress { get; set; }
    }

    internal class UpdateAddressCommandHandler : IRequestHandler<UpdateAddressCommand, UpdateAddressCommandResult>
    {
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IMasterDataRepository<CountryMasterData> _countryRepository;
        private readonly IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> _masterDataRepository;
        private readonly IMasterDataRepository<SubDistrictMasterData> _subDistrictRepository;
        private readonly IMediator _mediator;

        public UpdateAddressCommandHandler(
            IVerificationRepository<KycApplication> repository,
            IMasterDataRepository<CountryMasterData> countryRepository,
            IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> masterDataRepository,
            IMasterDataRepository<SubDistrictMasterData> subDistrictRepository,
            IMediator mediator)
        {
            _repository = repository;
            _countryRepository = countryRepository;
            _masterDataRepository = masterDataRepository;
            _subDistrictRepository = subDistrictRepository;
            _mediator = mediator;
        }

        public async Task<UpdateAddressCommandResult> Handle(UpdateAddressCommand request, CancellationToken cancellationToken)
        {
            var application = await _repository.GetEntityByIdAsync(request.ApplicationId, skipCache: true);
            application.Address = new Domain.Models.Verification.Kyc.Address
            {
                Current = await CreateAddressInformation(request.CurrentAddress),
                HouseRegisteredAddress = await CreateAddressInformation(request.HouseRegisteredAddress)
            };

            await _mediator.Send(new UpdateKycApplicationCommand.UpdateKycApplicationCommand
            {
                Application = application,
                NextState = request.NextState
            }, cancellationToken);
            return new UpdateAddressCommandResult();
        }

        private bool IsThaiInvestor(Domain.Models.Verification.MasterData.MasterData model) =>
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
                Address1 = address.Address1,
                Address2 = address.Address2,
                PostalCode = address.PostalCode,
                City = address.City,
                State = address.StateProvince
            };

            return result;
        }
    }
}
