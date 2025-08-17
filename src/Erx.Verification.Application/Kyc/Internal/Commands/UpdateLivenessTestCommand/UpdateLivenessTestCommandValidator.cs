using Erx.Verification.Application.PipelineBehaviors;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UpdateLivenessTestCommand
{
    internal class UpdateLivenessTestCommandValidator : AbstractValidator<UpdateLivenessTestCommand>
    {
        private readonly IValidator<UpdateKycApplicationRequest> _validator;

        public UpdateLivenessTestCommandValidator(IValidator<UpdateKycApplicationRequest> validator)
        {
            _validator = validator;
        }

        public override Task<ValidationResult> ValidateAsync(ValidationContext<UpdateLivenessTestCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e).SetValidator(_validator);

            return base.ValidateAsync(context, cancellation);
        }
    }
}
