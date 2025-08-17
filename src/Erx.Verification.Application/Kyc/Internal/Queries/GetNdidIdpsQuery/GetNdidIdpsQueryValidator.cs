using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetNdidIdpsQuery
{
    internal class GetNdidIdpsQueryValidator : AbstractValidator<GetNdidIdpsQuery>
    {
        public GetNdidIdpsQueryValidator()
        {
        }

        public override Task<ValidationResult> ValidateAsync(ValidationContext<GetNdidIdpsQuery> context, CancellationToken cancellation = new CancellationToken())
        {
            return base.ValidateAsync(context, cancellation);
        }
    }
}
