using Erx.Verification.Application.PipelineBehaviors;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UpdateSuitabilityTestCommand
{
    internal class UpdateKnowledgeTestCorrectAnswerCommandValidator : AbstractValidator<UpdateSuitabilityTestCommand>
    {
        private readonly IValidator<UpdateKycApplicationRequest> _validator;

        public UpdateKnowledgeTestCorrectAnswerCommandValidator(IValidator<UpdateKycApplicationRequest> validator)
        {
            _validator = validator;
        }

        public override Task<ValidationResult> ValidateAsync(ValidationContext<UpdateSuitabilityTestCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e).SetValidator(_validator);

            RuleFor(e => e.Answer).NotEmpty();

            RuleFor(e => e.Question).NotEmpty();

            RuleFor(e => e.Number).NotEmpty();

            RuleFor(e => e.Score).NotEmpty();

            return base.ValidateAsync(context, cancellation);
        }
    }
}
