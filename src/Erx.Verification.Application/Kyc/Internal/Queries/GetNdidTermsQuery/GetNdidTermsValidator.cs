using Erx.Verification.Application.PipelineBehaviors;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;


namespace Erx.Verification.Application.Kyc.Internal.Queries.GetNdidTermsQuery
{
    internal class GetNdidTermsValidator : AbstractValidator<GetNdidTermsQuery>
    {
        public GetNdidTermsValidator()
        {
        }

        public override Task<ValidationResult> ValidateAsync(ValidationContext<GetNdidTermsQuery> context, CancellationToken cancellation = new CancellationToken())
        {
            return base.ValidateAsync(context, cancellation);
        }
    }
}
