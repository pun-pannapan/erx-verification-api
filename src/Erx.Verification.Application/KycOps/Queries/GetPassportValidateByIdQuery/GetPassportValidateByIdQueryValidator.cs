using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.KycOps.Queries.GetPassportValidateByIdQuery
{
    internal class GetPassportValidateByIdQueryValidator : AbstractValidator<GetPassportValidateByIdQuery>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<GetPassportValidateByIdQuery> context, CancellationToken cancellation = new CancellationToken())
        {
            return base.ValidateAsync(context, cancellation);
        }
    }
}
