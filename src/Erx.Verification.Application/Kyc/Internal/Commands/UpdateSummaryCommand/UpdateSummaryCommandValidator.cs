using Erx.Verification.Application.PipelineBehaviors;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UpdateSummaryCommand
{
    internal class UpdateSummaryCommandValidator : AbstractValidator<UpdateSummaryCommand>
    {
        private readonly IValidator<UpdateKycApplicationRequest> _validator;

        public UpdateSummaryCommandValidator(IValidator<UpdateKycApplicationRequest> validator)
        {
            _validator = validator;
        }

        public override Task<ValidationResult> ValidateAsync(ValidationContext<UpdateSummaryCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e).SetValidator(_validator);

            return base.ValidateAsync(context, cancellation);
        }
    }
}
