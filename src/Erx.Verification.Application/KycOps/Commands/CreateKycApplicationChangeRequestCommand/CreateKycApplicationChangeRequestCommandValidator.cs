using Erx.Verification.Application.ExtensionMethods;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.Kyc.Shared.Interfaces;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.ChangeRequest;
using Erx.Verification.Domain.Models.Verification.Kyc;
using Erx.Verification.Domain.Models.Verification.MasterData;
using FluentValidation;
using FluentValidation.Results;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.KycOps.Commands.CreateKycApplicationChangeRequestCommand
{
    internal class CreateKycApplicationChangeRequestCommandValidator : AbstractValidator<CreateKycApplicationChangeRequestCommand>
    {
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IMasterDataRepository<TitleMasterData> _titleRepository;
        private readonly IMasterDataRepository<NationalityMasterData> _nationalityRepository;
        private readonly IVerificationRepository<KycApplicationChangeRequest> _changeRequestRepository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IValidator<IAddress> _addressValidator;
        private readonly IValidator<ISourceOfIncome> _sourceOfIncomeValidator;
        private readonly IValidator<IOccupation> _occupationValidator;
        private readonly IValidator<IPepRelationship> _pepValidator;

        public CreateKycApplicationChangeRequestCommandValidator(
            IVerificationRepository<KycApplication> repository,
            IMasterDataRepository<TitleMasterData> titleRepository,
            IMasterDataRepository<NationalityMasterData> nationalityRepository,
            IVerificationRepository<KycApplicationChangeRequest> changeRequestRepository,
            IDateTimeProvider dateTimeProvider,
            IValidator<IAddress> addressValidator,
            IValidator<ISourceOfIncome> sourceOfIncomeValidator,
            IValidator<IOccupation> occupationValidator,
            IValidator<IPepRelationship> pepValidator)
        {
            _repository = repository;
            _titleRepository = titleRepository;
            _nationalityRepository = nationalityRepository;
            _changeRequestRepository = changeRequestRepository;
            _dateTimeProvider = dateTimeProvider;
            _addressValidator = addressValidator;
            _sourceOfIncomeValidator = sourceOfIncomeValidator;
            _occupationValidator = occupationValidator;
            _pepValidator = pepValidator;
        }

        public override async Task<ValidationResult> ValidateAsync(ValidationContext<CreateKycApplicationChangeRequestCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.Name).NotEmpty();

            RuleFor(e => e.Id)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MustValidId(_repository)
                .MustAsync(async (id, cancellationToken) =>
                {
                    var query = await _changeRequestRepository.QueryDefinitionAsync(e =>
                        e.Where(f => f.Before.Id == id),
                        cancellationToken: cancellationToken);

                    return !query.Any(e => e.Status == ChangeRequestStatus.Pending);
                })
                .WithMessage("Unable to edit this application. It is pending on data approval process.");

            IdentityStatusRules();

            GeneralInformationRules();

            await IdentificationRulesAsync(context);

            RuleFor(e => e.HouseRegisteredAddress).NotEmpty();
            When(e => e?.HouseRegisteredAddress is not null, () =>
            {
                RuleFor(e => e.HouseRegisteredAddress).SetValidator(_addressValidator);
            });

            RuleFor(e => e.WorkAddress).NotEmpty();
            When(e => e?.WorkAddress is not null, () =>
            {
                RuleFor(e => e.WorkAddress).SetValidator(_addressValidator);
            });

            RuleFor(e => e.CurrentAddress).NotEmpty();

            When(e => e.CurrentAddress is not null, () =>
            {
                RuleFor(e => e.CurrentAddress).SetValidator(_addressValidator);
            });

            When(e => e.Occupation is not null, () =>
            {
                RuleFor(e => e.Occupation).SetValidator(_occupationValidator);

                RuleFor(e => e.Occupation).SetValidator(_sourceOfIncomeValidator);
            });

            When(e => e.Family is not null, () =>
            {
                When(e => e.Family.Pep?.IsPep is not null && e.Family.Pep.IsPep.Value, () =>
                {
                    RuleFor(e => e.Family.Pep).SetValidator(_pepValidator);
                });

                When(e => e.Family.Aml is not null && e.Family.Aml.IsAml, () =>
                {
                    RuleFor(e => e.Family.Aml.Description).NotEmpty();

                    RuleFor(e => e.Family.Aml.Year).NotEmpty();
                });

                When(e => e.Family.Spouse is not null, () =>
                {
                    When(e => e.Family.Spouse.IsRisk3Occupation, () =>
                    {
                        RuleFor(e => e.Family.Spouse).SetValidator(_occupationValidator);
                    });

                    RuleFor(e => e.Family.Spouse.FirstName).NotEmpty();

                    RuleFor(e => e.Family.Spouse.LastName).NotEmpty();
                });
            });

            return await base.ValidateAsync(context, cancellation);
        }

        private void IdentityStatusRules()
        {
            When(e => !string.IsNullOrWhiteSpace(e.MatiVerification), () =>
            {
                RuleFor(e => e.MatiVerification)
                    .Cascade(CascadeMode.Stop)
                    .NotEmpty()
                    .EnumType(typeof(IdentityStatus));
            });

            When(e => !string.IsNullOrWhiteSpace(e.Dopa), () =>
            {
                RuleFor(e => e.Dopa)
                    .Cascade(CascadeMode.Stop)
                    .NotEmpty()
                    .EnumType(typeof(IdentityStatus));
            });

            When(e => !string.IsNullOrWhiteSpace(e.Led), () =>
            {
                RuleFor(e => e.Led)
                    .Cascade(CascadeMode.Stop)
                    .NotEmpty()
                    .EnumType(typeof(IdentityStatus));
            });

            When(e => !string.IsNullOrWhiteSpace(e.ComplyAdvantage), () =>
            {
                RuleFor(e => e.ComplyAdvantage)
                    .Cascade(CascadeMode.Stop)
                    .NotEmpty()
                    .EnumType(typeof(IdentityStatus));
            });
        }

        private void GeneralInformationRules()
        {
            RuleFor(e => e.GeneralInformation.TitleId)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MasterDataIdMustExists(_titleRepository, MasterDataType.Title);

            When(e => Validators.IsTitleRequiredDescription(e.GeneralInformation.TitleId),
                () =>
                {
                    RuleFor(e => e.GeneralInformation.TitleDescription).NotEmpty();
                });

            RuleFor(e => e.GeneralInformation.FirstNameEnglish).NotEmpty();

            RuleFor(e => e.GeneralInformation.LastNameEnglish).NotEmpty();

            RuleFor(e => e.GeneralInformation.EmailAddress)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .EmailAddress();

            RuleFor(e => e.GeneralInformation.NationalityId)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MasterDataIdMustExists(_nationalityRepository, MasterDataType.Nationality);

            RuleFor(e => e.GeneralInformation.DateOfBirth)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .DateTimeFormat("yyyy-MM-dd")
                .AgeOverByDate(20, _dateTimeProvider);
        }

        private async Task IdentificationRulesAsync(ValidationContext<CreateKycApplicationChangeRequestCommand> context)
        {
            var nationality = await _nationalityRepository.GetEntityByIdAsync(context.InstanceToValidate?.GeneralInformation?.NationalityId, MasterDataType.Nationality);

            if (nationality is not null && nationality.IsThai)
            {
                When(e => !string.IsNullOrWhiteSpace(e.Identification.Id), () =>
                {
                    RuleFor(e => e.Identification.Id)
                        .Cascade(CascadeMode.Stop)
                        .NotEmpty()
                        .ThaiIdCardNumber();

                    RuleFor(e => e.Identification.LaserId).NotEmpty();
                });
            }

            RuleFor(e => e.Identification.DateOfExpiry)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .DateTimeFormat("yyyy-MM-dd")
                .MustNotExpired(_dateTimeProvider);
        }
    }
}
