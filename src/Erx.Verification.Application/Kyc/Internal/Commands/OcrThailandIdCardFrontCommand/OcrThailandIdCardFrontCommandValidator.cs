using Erx.Verification.Application.ExtensionMethods;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Models.Verification.Kyc;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.OcrThailandIdCardFrontCommand
{
    internal class OcrThailandIdCardFrontCommandValidator : AbstractValidator<OcrThailandIdCardFrontCommand>
    {
        private readonly IVerificationRepository<KycApplication> _repository;

        public OcrThailandIdCardFrontCommandValidator(IVerificationRepository<KycApplication> repository)
        {
            _repository = repository;
        }

        public override async Task<ValidationResult> ValidateAsync(ValidationContext<OcrThailandIdCardFrontCommand> context, CancellationToken cancellation = new CancellationToken())
        {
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

            RuleFor(e => e.InvestorGuid)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MustValidInvestorId();

            RuleFor(e => e.InvestorId).NotEmpty();

            RuleFor(e => e.OktaId).NotEmpty();

            RuleFor(e => e.ApplicationId)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MustValidId(_repository);

            RuleFor(e => e.File)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .FileNotEmpty();

            return await base.ValidateAsync(context, cancellation);
        }
    }
}
