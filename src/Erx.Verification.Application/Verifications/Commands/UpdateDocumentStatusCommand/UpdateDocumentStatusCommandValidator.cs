using Erx.Verification.Domain.Enums;
using FluentValidation;

namespace Erx.Verification.Application.Verifications.Commands.UpdateDocumentStatusCommand
{
    internal class UpdateDocumentStatusCommandValidator : AbstractValidator<UpdateDocumentStatusCommand>
    {
        public UpdateDocumentStatusCommandValidator()
        {
            RuleFor(e => e.InvestorId).NotEmpty();
            RuleFor(e => e.DocumentId).NotEmpty();
            RuleFor(e => e.Name).NotEmpty();
            RuleFor(e => e.Status)
                .Cascade(CascadeMode.Stop)
                .Must(e => e is VerificationStatus.Approved or VerificationStatus.Rejected)
                .WithMessage("Only Approve or Rejected are allowed")
                .Must((obj, e) => e == VerificationStatus.Approved ||
                                  (e == VerificationStatus.Rejected && !string.IsNullOrWhiteSpace(obj.RejectReason)))
                .WithMessage("Rejection must include reason");
        }
    }
}
