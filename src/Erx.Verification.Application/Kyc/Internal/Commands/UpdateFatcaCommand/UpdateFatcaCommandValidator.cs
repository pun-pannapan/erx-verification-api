using Erx.Verification.Application.ExtensionMethods;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Models.Verification.Kyc;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UpdateFatcaCommand
{
    internal class UpdateFatcaCommandValidator : AbstractValidator<UpdateFatcaCommand>
    {
        private readonly IValidator<UpdateKycApplicationRequest> _validator;
        private readonly IVerificationRepository<KycApplication> _repository;

        public UpdateFatcaCommandValidator(IValidator<UpdateKycApplicationRequest> validator, IVerificationRepository<KycApplication> repository)
        {
            _validator = validator;
            _repository = repository;
        }

        public override async Task<ValidationResult> ValidateAsync(ValidationContext<UpdateFatcaCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e).SetValidator(_validator);

            if (string.IsNullOrWhiteSpace(context.InstanceToValidate.ApplicationId))
                return await base.ValidateAsync(context, cancellation);

            var application = await _repository.GetEntityByIdAsync(context.InstanceToValidate.ApplicationId);
            var isW9Uploaded = application?.Fatca is not null && !string.IsNullOrWhiteSpace(application.Fatca?.W9ReferenceId);
            When(e => !isW9Uploaded && (e.IsUsCitizen || e.IsPermanentResident || e.IsUsTaxPayer), () =>
            {
                RuleFor(e => e.W9)
                    .Cascade(CascadeMode.Stop)
                    .NotEmpty()
                    .FileNotEmpty();
            });

            var isW8BenUploaded = application?.Fatca is not null && !string.IsNullOrWhiteSpace(application.Fatca?.W8BenReferenceId);
            var isSurrenderCitizenshipUploaded = application?.Fatca is not null && !string.IsNullOrWhiteSpace(application.Fatca?.SurrenderCitizenshipReferenceId);
            When(e => !isW8BenUploaded && !isSurrenderCitizenshipUploaded && e.IsSurrenderedCitizenship, () =>
            {
                RuleFor(e => e.W8Ben)
                    .Cascade(CascadeMode.Stop)
                    .NotEmpty()
                    .FileNotEmpty();

                RuleFor(e => e.SurrenderCitizenship)
                    .Cascade(CascadeMode.Stop)
                    .NotEmpty()
                    .FileNotEmpty();
            });

            When(e => !e.IsUsTaxPayer && !e.IsPermanentResident && !e.IsSurrenderedCitizenship && !e.IsUsCitizen, () =>
            {
                RuleFor(e => e.W8Ben).Empty();

                RuleFor(e => e.W9).Empty();

                RuleFor(e => e.SurrenderCitizenship).Empty();
            });

            return await base.ValidateAsync(context, cancellation);
        }
    }
}
