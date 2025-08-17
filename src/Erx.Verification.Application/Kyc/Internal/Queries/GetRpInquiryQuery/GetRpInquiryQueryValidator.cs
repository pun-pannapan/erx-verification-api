using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetRpInquiryQuery
{
    internal class GetRpInquiryQueryValidator : AbstractValidator<GetRpInquiryQuery>
    {
        public GetRpInquiryQueryValidator()
        {
        }

        public override Task<ValidationResult> ValidateAsync(ValidationContext<GetRpInquiryQuery> context, CancellationToken cancellation = new CancellationToken())
        {
            return base.ValidateAsync(context, cancellation);
        }
    }
}
