using Erx.Verification.Application.ExtensionMethods;
using Erx.Verification.Domain.Enums;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.MasterData.Queries.TitleDataQuery
{
    internal class TitleDataQueryValidator : AbstractValidator<TitleDataQuery>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<TitleDataQuery> context, CancellationToken cancellation = new CancellationToken())
        {
            When(e => !string.IsNullOrWhiteSpace(e.Type), () =>
            {
                RuleFor(e => e.Type).EnumType(typeof(TitleType));
            });
            return base.ValidateAsync(context, cancellation);
        }
    }
}
