using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UpdateExchangeInvestorCommand
{
    internal class UpdateExchangeInvestorCommandValidator : AbstractValidator<UpdateExchangeInvestorCommand>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<UpdateExchangeInvestorCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.Application).NotEmpty();

            //When(e => e.Application is not null, () =>
            //{
            //    RuleFor(e => e.Application.MatiVerification).NotEmpty();
            //    When(e => e.Application.MatiVerification is not null, () =>
            //    {
            //        RuleFor(e => e.Application.MatiVerification.Status).Must(e => e == IdentityStatus.Completed);
            //    });

            //    RuleFor(e => e.Application.Dopa).NotEmpty();
            //    When(e => e.Application.Dopa is not null, () =>
            //    {
            //        RuleFor(e => e.Application.Dopa.Status).Must(e => e == IdentityStatus.Completed);
            //    });

            //    RuleFor(e => e.Application.Led).NotEmpty();
            //    When(e => e.Application.Led is not null, () =>
            //    {
            //        RuleFor(e => e.Application.Led.Status).Must(e => e == IdentityStatus.Completed);
            //    });

            //    RuleFor(e => e.Application.ComplyAdvantage).NotEmpty();
            //    When(e => e.Application.ComplyAdvantage is not null, () =>
            //    {
            //        RuleFor(e => e.Application.ComplyAdvantage.Status).Must(e => e == IdentityStatus.Completed);
            //    });

            //    RuleFor(e => e.Application.RiskLevel3).NotEmpty();
            //    When(e => e.Application.RiskLevel3 is not null, () =>
            //    {
            //        RuleFor(e => e.Application.RiskLevel3.Status).Must(e => e == IdentityStatus.Completed);
            //    });

            //    RuleFor(e => e.Application.Family).NotEmpty();

            //    RuleFor(e => e.Application.Address).NotEmpty();
            //    When(e => e.Application.Address is not null, () =>
            //    {
            //        RuleFor(e => e.Application.Address.Current).NotEmpty();
            //    });

            //    RuleFor(e => e.Application.Nationality).NotEmpty();
            //});

            return base.ValidateAsync(context, cancellation);
        }
    }
}
