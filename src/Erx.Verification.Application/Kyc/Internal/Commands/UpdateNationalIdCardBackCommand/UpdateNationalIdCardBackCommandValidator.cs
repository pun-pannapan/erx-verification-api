using Erx.Verification.Application.ExtensionMethods;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Models.Verification.Kyc;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UpdateNationalIdCardBackCommand
{
    internal class UpdateNationalIdCardBackCommandValidator : AbstractValidator<UpdateNationalIdCardBackCommand>
    {
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IValidator<UpdateKycApplicationRequest> _validator;

        public UpdateNationalIdCardBackCommandValidator(
            IVerificationRepository<KycApplication> repository,
            IValidator<UpdateKycApplicationRequest> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public override async Task<ValidationResult> ValidateAsync(ValidationContext<UpdateNationalIdCardBackCommand> context, CancellationToken cancellation = new CancellationToken())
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

            return await base.ValidateAsync(context, cancellation);
        }
    }
}
