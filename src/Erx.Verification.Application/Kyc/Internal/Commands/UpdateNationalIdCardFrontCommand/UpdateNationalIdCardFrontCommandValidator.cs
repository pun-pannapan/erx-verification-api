using Erx.Verification.Application.ExtensionMethods;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Exchange;
using Erx.Verification.Domain.Models.Verification.Kyc;
using Erx.Verification.Domain.Models.Verification.MasterData;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UpdateNationalIdCardFrontCommand
{
    internal class UpdateNationalIdCardFrontCommandValidator : AbstractValidator<UpdateNationalIdCardFrontCommand>
    {
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IExchangeRepository<Investor> _repositoryInvestor;
        private readonly IMasterDataRepository<TitleMasterData> _titleRepository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IValidator<UpdateKycApplicationRequest> _validator;

        public UpdateNationalIdCardFrontCommandValidator(
            IVerificationRepository<KycApplication> repository,
            IExchangeRepository<Investor> repositoryInvestor,
            IMasterDataRepository<TitleMasterData> titleRepository,
            IDateTimeProvider dateTimeProvider,
            IValidator<UpdateKycApplicationRequest> validator)
        {
            _repository = repository;
            _repositoryInvestor = repositoryInvestor;
            _titleRepository = titleRepository;
            _dateTimeProvider = dateTimeProvider;
            _validator = validator;
        }

        public override async Task<ValidationResult> ValidateAsync(ValidationContext<UpdateNationalIdCardFrontCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e).SetValidator(_validator);

            var isThaiNationality = await Validators.IsThaiNationalityAsync(_repository, context.InstanceToValidate.ApplicationId);
            if (!isThaiNationality.HasValue)
            {
                context.AddFailure("Unable to determine nationality, please update nationality");
                return await base.ValidateAsync(context, cancellation);
            }

            if (!isThaiNationality.Value)
            {
                context.AddFailure("Only Thai nationality is allowed");
                return await base.ValidateAsync(context, cancellation);
            }

            RuleFor(e => e.IdCardNumber)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .ThaiIdCardNumber()
                .IsNotDuplicateThaiIdCardNumber(_repositoryInvestor, context.InstanceToValidate.InvestorId)
                .IsNotDuplicateThaiIdCardNumber(_repository, context.InstanceToValidate.InvestorGuid);

            RuleFor(e => e.TitleId)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MasterDataIdMustExists(_titleRepository, MasterDataType.Title);

            When(e => Validators.IsTitleRequiredDescription(e.TitleId),
                () =>
                {
                    RuleFor(e => e.TitleDescription).NotEmpty();
                });

            RuleFor(e => e.DateOfExpiry)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .DateTimeFormat("yyyy-MM-dd")
                .MustNotExpired(_dateTimeProvider);

            RuleFor(e => e.DateOfBirth)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .DateTimeFormat("yyyy-MM-dd")
                .AgeOverByDate(20, _dateTimeProvider);

            RuleFor(e => e.FirstNameThai).NotEmpty();

            RuleFor(e => e.LastNameThai).NotEmpty();

            RuleFor(e => e.FirstNameEnglish).NotEmpty();

            RuleFor(e => e.LastNameEnglish).NotEmpty();

            return await base.ValidateAsync(context, cancellation);
        }
    }
}
