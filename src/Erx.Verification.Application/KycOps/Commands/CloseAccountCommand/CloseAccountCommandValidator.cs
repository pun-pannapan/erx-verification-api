using Erx.Verification.Application.ExtensionMethods;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Models.Exchange;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.KycOps.Commands.CloseAccountCommand;

internal class CloseAccountCommandValidator : AbstractValidator<CloseAccountCommand>
{
    private readonly IExchangeRepository<Investor> _repository;

    public CloseAccountCommandValidator(IExchangeRepository<Investor> repository)
    {
        _repository = repository;
    }

    public override Task<ValidationResult> ValidateAsync(ValidationContext<CloseAccountCommand> context, CancellationToken cancellation = new CancellationToken())
    {
        RuleFor(e => e.InvestorId)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .MustValidInvestorUuid()
            .MustAsync(async (id, token) =>
            {
                var investor = await _repository.GetEntityByIdAsync(id, skipCache: true);
                return investor is not null;
            })
            .WithMessage("Investor not found");

        return base.ValidateAsync(context, cancellation);
    }
}
