using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetSummaryQuery
{
    public class GetSummaryQuery : KycApplicationRequest, IRequest<GetSummaryQueryResult>
    {
    }

    internal class GetSummaryQueryHandler : IRequestHandler<GetSummaryQuery, GetSummaryQueryResult>
    {
        private readonly IVerificationRepository<KycApplication> _repository;

        public GetSummaryQueryHandler(IVerificationRepository<KycApplication> repository)
        {
            _repository = repository;
        }

        public async Task<GetSummaryQueryResult> Handle(GetSummaryQuery request, CancellationToken cancellationToken)
        {
            var application = await _repository.GetEntityByIdAsync(request.ApplicationId);
            if (application is null) return new GetSummaryQueryResult();
            return new GetSummaryQueryResult
            {
                Identity = new Identity
                {
                    IdCardNumber = application.NationalIdCard?.IdCardNumber,
                    LaserId = application.NationalIdCard?.LaserId,
                    PassportNumber = application.Passport?.PassportNumber,
                    ExpiryDate = application.NationalIdCard?.ExpiryDate ?? application.Passport?.ExpiryDate,
                    ThaiTaxId = application.Passport?.ThaiTaxId,
                    DateOfBirth = application.DateOfBirth,
                    FirstNameEnglish = application.FirstNameEnglish,
                    FirstNameThai = application.FirstNameThai,
                    LastNameEnglish = application.LastNameEnglish,
                    LastNameThai = application.LastNameThai,
                    MiddleNameEnglish = application.MiddleNameEnglish,
                    MiddleNameThai = application.MiddleNameThai,
                    Nationality = application.Nationality,
                    Title = application.Title,
                },
                CurrentAddress = CreateAddress(application.Address?.Current),
                HouseRegisteredAddress = CreateAddress(application.Address?.HouseRegisteredAddress),
                Occupation = application.Occupation is null ? default : new OccupationInformation
                {
                    Address = CreateAddress(application.Occupation?.CompanyAddress),
                    BusinessType = application.Occupation.BusinessType,
                    CompanyName = application.Occupation.CompanyName,
                    EducationLevel = application.Occupation.EducationLevel,
                    IncomeInformation = application.Occupation.IncomeInformation,
                    InvestmentObjective = application.Occupation.InvestmentObjective,
                    JobTitle = application.Occupation.JobTitle,
                    Occupation = application.Occupation.Occupation
                },
                FamilyInformation = application.Family is null
                    ? default
                    : new FamilyInformation
                    {
                        IsRisk3Occupation = application.Family?.Spouse?.IsRisk3Occupation,

                        Occupation = application.Family?.Spouse?.Occupation,
                        BusinessType = application.Family?.Spouse?.BusinessType,
                        JobTitle = application.Family?.Spouse?.JobTitle,
                        CompanyName = application.Family?.Spouse?.CompanyName,

                        AmlDescription = application.Family?.Aml?.Description,
                        AmlYear = application.Family?.Aml?.Year,
                        IsAml = application.Family?.Aml?.IsAml,

                        Title = application.Family?.Spouse?.Title,
                        FirstName = application.Family?.Spouse?.FirstName,
                        MiddleName = application.Family?.Spouse?.MiddleName,
                        LastName = application.Family?.Spouse?.LastName,

                        IsMarried = application.Family?.IsMarried,

                        IsPep = application.Family?.Pep?.IsPep,
                        Name = application.Family?.Pep?.Name,
                        Relationship = application.Family?.Pep?.Relationship,

                        IsUltimateBeneficialOwner = application.Family?.IsUltimateBeneficialOwner ?? false
                    },
                /*
                Fatca = application.Fatca is null ? default : new Fatca
                {
                    IsPermanentResident = application.Fatca.IsPermanentResident,
                    IsSurrenderedCitizenship = application.Fatca.IsSurrenderedCitizenship,
                    IsUsCitizen = application.Fatca.IsUsCitizen,
                    IsUsTaxPayer = application.Fatca.IsUsTaxPayer,
                    IsAcceptedTermsAndConditions = application.Fatca.IsAcceptedTermsAndConditions
                },
                */
                Fatca = null,
                SuitabilityTest = application.SuitabilityTest?.Questions is null ||
                                  !application.SuitabilityTest.Questions.Any()
                    ? default
                    : new SuitabilityTest
                    {
                        Score = application.SuitabilityTest.Questions.Sum(e => e.Score)
                    },
                KnowledgeTest = application.KnowledgeTest is null ? default : new KnowledgeTest
                {
                    Status = application.KnowledgeTest.Status,
                    LastUpdateDateTime = application.KnowledgeTest.LastUpdateDateTime,
                    QuestionFormId = application.KnowledgeTest.QuestionFormId,
                    PassedQuestions = application.KnowledgeTest.PassedQuestions,
                    IsKnowledgeTestCompleted = application.KnowledgeTest.IsKnowledgeTestCompleted ?? false
                }
            };
        }

        private static Address CreateAddress(AddressInformation address)
        {
            if (address is null) return default;
            return new Address
            {
                Province = address.ThailandAddress?.Province,
                District = address.ThailandAddress?.District,
                SubDistrict = address.ThailandAddress?.SubDistrict,
                Address1 = address.ThailandAddress?.Address1 ?? address?.ForeignAddress?.Address1,
                Address2 = address.ThailandAddress?.Address2 ?? address?.ForeignAddress?.Address2,
                AddressNumber = address.ThailandAddress?.AddressNumber ?? address?.ForeignAddress?.AddressNumber,
                Country = address.Country,
                PostalCode = address.ThailandAddress?.SubDistrict?.PostalCode ?? address.ForeignAddress?.PostalCode,
                City = address.ForeignAddress?.City,
                StateProvince = address.ForeignAddress?.State
            };
        }
    }
}
