using Erx.Verification.Application.ExtensionMethods;
using Erx.Verification.Application.PipelineBehaviors;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetKnowledgeTestQuestionsQuery
{
    internal class GetKnowledgeTestQuestionsQueryValidator : AbstractValidator<GetKnowledgeTestQuestionsQuery>
    {
        private readonly IValidator<KycApplicationRequest> _validator;

        public GetKnowledgeTestQuestionsQueryValidator(IValidator<KycApplicationRequest> validator)
        {
            _validator = validator;
        }

        public override Task<ValidationResult> ValidateAsync(ValidationContext<GetKnowledgeTestQuestionsQuery> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.InvestorGuid)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MustValidInvestorId();

            RuleFor(e => e.InvestorId).NotEmpty();

            RuleFor(e => e.OktaId).NotEmpty();

            return base.ValidateAsync(context, cancellation);
        }
    }
}
