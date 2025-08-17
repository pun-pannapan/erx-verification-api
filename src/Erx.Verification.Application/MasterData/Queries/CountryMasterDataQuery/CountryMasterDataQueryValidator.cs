using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.MasterData.Queries.CountryMasterDataQuery
{
    internal class CountryMasterDataQueryValidator : AbstractValidator<CountryMasterDataQuery>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<CountryMasterDataQuery> context, CancellationToken cancellation = new CancellationToken())
        {
            return base.ValidateAsync(context, cancellation);
        }
    }
}
