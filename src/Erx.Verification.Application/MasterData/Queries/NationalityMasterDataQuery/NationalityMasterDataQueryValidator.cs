using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.MasterData.Queries.NationalityMasterDataQuery
{
    internal class NationalityMasterDataQueryValidator : AbstractValidator<NationalityMasterDataQuery>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<NationalityMasterDataQuery> context, CancellationToken cancellation = new CancellationToken())
        {
            return base.ValidateAsync(context, cancellation);
        }
    }
}
