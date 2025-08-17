using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.MasterData.Queries.SubDistrictQuery
{
    internal class SubDistrictQueryValidator : AbstractValidator<SubDistrictQuery>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<SubDistrictQuery> context, CancellationToken cancellation = new CancellationToken())
        {
            return base.ValidateAsync(context, cancellation);
        }
    }
}
