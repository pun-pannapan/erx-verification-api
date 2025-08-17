using Erx.Verification.Application.PipelineBehaviors;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UpdateKnowledgeTestCorrectAnswerCommand
{
    internal class UpdateKnowledgeTestCorrectAnswerCommandValidator : AbstractValidator<UpdateKnowledgeTestCorrectAnswerCommand>
    {
        private readonly IValidator<UpdateKycApplicationRequest> _validator;

        public UpdateKnowledgeTestCorrectAnswerCommandValidator(IValidator<UpdateKycApplicationRequest> validator)
        {
            _validator = validator;
        }

        public override Task<ValidationResult> ValidateAsync(ValidationContext<UpdateKnowledgeTestCorrectAnswerCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e).SetValidator(_validator);

            RuleFor(e => e.QuestionFormId).NotEmpty();

            RuleFor(e => e.PassedQuestion).NotEmpty();

            return base.ValidateAsync(context, cancellation);
        }
    }
}
