using AutoMapper;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.KycOps.Queries.GetKycApplicationByIdQuery;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.ChangeRequest;
using Erx.Verification.Domain.Models.Verification.Kyc;
using ERX;
using MediatR;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Address = Erx.Verification.Application.KycOps.Queries.GetKycApplicationByIdQuery.Address;

namespace Erx.Verification.Application.KycOps.Queries.GetKycApplicationChangeRequestByIdQuery
{
    public class GetKycApplicationChangeRequestByIdQuery : IRequest<GetKycApplicationChangeRequestByIdQueryResult>
    {
        public string Id { get; set; }
    }

    internal class GetKycApplicationChangeRequestByIdQueryHandler : IRequestHandler<GetKycApplicationChangeRequestByIdQuery, GetKycApplicationChangeRequestByIdQueryResult>
    {
        private readonly IMapper _mapper;
        private readonly IVerificationRepository<KycApplicationChangeRequest> _changeRequestRepository;

        public GetKycApplicationChangeRequestByIdQueryHandler(
            IMapper mapper,
            IVerificationRepository<KycApplicationChangeRequest> changeRequestRepository)
        {
            _mapper = mapper;
            _changeRequestRepository = changeRequestRepository;
        }

        public async Task<GetKycApplicationChangeRequestByIdQueryResult> Handle(GetKycApplicationChangeRequestByIdQuery request, CancellationToken cancellationToken)
        {
            var changeRequest = await _changeRequestRepository.GetEntityByIdAsync(request.Id);
            if (changeRequest is null) return default;
            return new GetKycApplicationChangeRequestByIdQueryResult
            {
                After = Map(changeRequest.After),
                Before = Map(changeRequest.Before)
            };
        }

        private GetKycApplicationByIdQueryResult Map(KycApplication app)
        {
            return new GetKycApplicationByIdQueryResult
            {
                Id = app.Id,
                OktaId = app.OktaId,
                InvestorId = Uuid.Parse(Guid.Parse(app.InvestorId)),
                GeneralInformation = _mapper.Map<GeneralInformation>(app),
                AccreditedInvestorType = app.AccreditedInvestorType,
                Hr02 = app.Hr02,
                Hr08 = app.Hr08,
                SpouseHr02 = app.SpouseHr02,
                SpouseHr08 = app.SpouseHr08,
                Identification = new Identification
                {
                    Id = app.NationalIdCard?.IdCardNumber ?? app.Passport?.PassportNumber,
                    LaserId = app.NationalIdCard?.LaserId,
                    DateOfExpiry = app.NationalIdCard?.ExpiryDate ?? app.Passport?.ExpiryDate,
                    ThaiTaxId = app.Passport?.ThaiTaxId
                },
                CurrentAddress = CreateAddress(app.Address?.Current),
                HouseRegisteredAddress = CreateAddress(app.Address?.HouseRegisteredAddress),
                WorkAddress = CreateAddress(app.Occupation?.CompanyAddress),
                Occupation = _mapper.Map<GetKycApplicationByIdQuery.OccupationInformation>(app.Occupation),
                Family = new GetKycApplicationByIdQuery.FamilyInformation
                {
                    IsMarried = app.Family?.IsMarried ?? false,
                    Spouse = app.Family?.Spouse is null ? default : new GetKycApplicationByIdQuery.Spouse
                    {
                        FirstName = app.Family?.Spouse?.FirstName,
                        LastName = app.Family?.Spouse?.LastName,
                        MiddleName = app.Family?.Spouse?.MiddleName,
                        CompanyName = app.Family?.Spouse?.CompanyName,
                        Title = app.Family?.Spouse?.Title,
                        Occupation = app.Family?.Spouse?.Occupation,
                        BusinessType = app.Family?.Spouse?.BusinessType,
                        JobTitle = app.Family?.Spouse?.JobTitle,
                        IsRisk3Occupation = app.Family?.Spouse?.IsRisk3Occupation
                    }
                },
                //Fatca = _mapper.Map<FatcaInformation>(app.Fatca),
                Fatca = null,
                Verification = new GetKycApplicationByIdQuery.Verification
                {
                    ComplyAdvantage = app.ComplyAdvantage?.Status ?? IdentityStatus.NotStarted,
                    Led = app.Led?.Status ?? IdentityStatus.NotStarted,
                    Dopa = app.Dopa?.Status ?? IdentityStatus.NotStarted,
                    Mati = app.MatiVerification?.Status ?? IdentityStatus.NotStarted,
                    AccreditedInvestorStatus = app.AccreditedInvestorStatus
                },
                Risk = new Risk
                {
                    IsPep = app.Family?.Pep?.IsPep ?? false,
                    Name = app.Family?.Pep?.Name,
                    Relationship = app.Family?.Pep?.Relationship,
                    IsAml = app.Family?.Aml?.IsAml ?? false,
                    Description = app.Family?.Aml?.Description,
                    Year = app.Family?.Aml?.Year,
                    RiskLevel = app.RiskLevel3?.RiskLevel ?? 0,
                    RiskLevel3Reasons = app.RiskLevel3?.Reasons?.Select(e => e.Message).ToList()
                },
                SuitabilityScore = app.SuitabilityTest?.Questions?.Sum(e => e.Score) ?? 0,
                IsXdInvestor = app.IsXdInvestor,
                DocumentVerificationStatus = app.NewForeignerRegister?.DocumentVerificationStatus 
            };
        }

        private static Address CreateAddress(AddressInformation address)
        {
            return address is null ? default : new Address
            {
                Country = address.Country,
                Province = address.ThailandAddress?.Province,
                District = address.ThailandAddress?.District,
                SubDistrict = address.ThailandAddress?.SubDistrict,

                Address1 = address.ThailandAddress?.Address1 ?? address.ForeignAddress?.Address1,
                Address2 = address.ThailandAddress?.Address2 ?? address.ForeignAddress?.Address2,
                AddressNumber = address.ThailandAddress?.AddressNumber ?? address.ForeignAddress?.AddressNumber,
                PostalCode = address.ThailandAddress?.SubDistrict?.PostalCode ?? address.ForeignAddress?.PostalCode,
                City = address.ForeignAddress?.City,
                StateProvince = address.ForeignAddress?.State
            };
        }
    }
}
