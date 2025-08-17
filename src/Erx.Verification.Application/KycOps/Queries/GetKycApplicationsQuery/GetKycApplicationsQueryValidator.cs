using Erx.Verification.Application.ExtensionMethods;
using Erx.Verification.Domain.Enums;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.KycOps.Queries.GetKycApplicationsQuery
{
    internal class GetKycApplicationsQueryValidator : AbstractValidator<GetKycApplicationsQuery>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<GetKycApplicationsQuery> context, CancellationToken cancellation = new CancellationToken())
        {
            When(x => !string.IsNullOrWhiteSpace(x.RegisteredDateTime), () =>
            {
                RuleFor(e => e.RegisteredDateTime).DateTimeFormat("yyyy-MM-dd");
            });

            When(x => !string.IsNullOrWhiteSpace(x.LastUpdateDateTime), () =>
            {
                RuleFor(e => e.LastUpdateDateTime).DateTimeFormat("yyyy-MM-dd");
            });

            When(x => !string.IsNullOrWhiteSpace(x.SubmittedDateTime), () =>
            {
                RuleFor(e => e.SubmittedDateTime).DateTimeFormat("yyyy-MM-dd");
            });

            When(x => !string.IsNullOrWhiteSpace(x.KycState), () =>
            {
                RuleFor(e => e.KycState).EnumType(typeof(KycState));
            });

            When(x => !string.IsNullOrWhiteSpace(x.AccreditedInvestorStatus), () =>
            {
                RuleFor(e => e.AccreditedInvestorStatus).EnumType(typeof(IdentityStatus));
            });

            When(x => !string.IsNullOrWhiteSpace(x.ComplyAdvantageVerification), () =>
            {
                RuleFor(e => e.ComplyAdvantageVerification).EnumType(typeof(IdentityStatus));
            });

            When(x => !string.IsNullOrWhiteSpace(x.LedVerification), () =>
            {
                RuleFor(e => e.LedVerification).EnumType(typeof(IdentityStatus));
            });

            When(x => !string.IsNullOrWhiteSpace(x.DopaVerification), () =>
            {
                RuleFor(e => e.DopaVerification).EnumType(typeof(IdentityStatus));
            });

            When(x => !string.IsNullOrWhiteSpace(x.MatiVerification), () =>
            {
                RuleFor(e => e.MatiVerification).EnumType(typeof(IdentityStatus));
            });

            When(x => !string.IsNullOrWhiteSpace(x.RiskLevel3), () =>
            {
                RuleFor(e => e.RiskLevel3).EnumType(typeof(IdentityStatus));
            });

            When(x => !string.IsNullOrWhiteSpace(x.SortColumn), () =>
            {
                RuleFor(e => e.SortColumn).NotEmpty();
                When(x => !string.IsNullOrWhiteSpace(x.SortBy), () =>
                {
                    RuleFor(e => e.SortBy).EnumType(typeof(SortColumnBy));
                });
            });

            return base.ValidateAsync(context, cancellation);
        }
    }
}
