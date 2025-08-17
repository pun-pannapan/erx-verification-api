using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Investors.Queries.GetPassportValidateListQuery
{
    internal class GetPassportValidateListQueryValidator : AbstractValidator<GetPassportValidateListQuery>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<GetPassportValidateListQuery> context, CancellationToken cancellation = new CancellationToken())
        {
            return base.ValidateAsync(context, cancellation);
        }
    }
}
