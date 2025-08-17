using FluentValidation;

namespace Erx.Verification.Application.Okta.Commands.ChangeUserPasswordCommand
{
    public class ChangeUserPasswordCommandValidator : AbstractValidator<ChangeUserPasswordCommand>
    {
        public ChangeUserPasswordCommandValidator()
        {
            RuleFor(e => e.OldPassword)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("Old password is required.")
                .NotEqual(e => e.NewPassword)
                .WithMessage("Old password and new password must not be the same.");

            RuleFor(e => e.NewPassword)
                .NotEmpty()
                .WithMessage("New password is required.");
        }
    }
}
