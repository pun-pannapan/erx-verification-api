using FluentValidation;

namespace Erx.Verification.Application.Investors.Commands.UploadInvestorFileCommand
{
    internal class UploadInvestorFileCommandValidator : AbstractValidator<UploadInvestorFileCommand>
    {
        public UploadInvestorFileCommandValidator()
        {
            RuleFor(e => e.InvestorId).NotEmpty();
            RuleFor(e => e.File).NotNull();
        }
    }
}
