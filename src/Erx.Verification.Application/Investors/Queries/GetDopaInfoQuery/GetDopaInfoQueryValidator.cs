using Erx.Verification.Application.ExtensionMethods;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Investors.Queries.GetDopaInfoQuery
{
    internal class GetDopaInfoQueryValidator : AbstractValidator<GetDopaInfoQuery>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<GetDopaInfoQuery> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.FirstName).NotEmpty();

            RuleFor(e => e.LastName).NotEmpty();

            RuleFor(e => e.DateOfBirth)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .DateTimeFormat("yyyy-MM-dd");

            RuleFor(e => e.ThailandIdCardNumber)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .ThaiIdCardNumber();

            RuleFor(e => e.LaserId).NotEmpty();

            return base.ValidateAsync(context, cancellation);
        }
    }
}
