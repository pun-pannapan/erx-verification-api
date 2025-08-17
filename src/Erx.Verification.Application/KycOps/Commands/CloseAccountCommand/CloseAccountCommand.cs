using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Models.Exchange;
using FluentValidation;
using FluentValidation.Results;
using MediatR;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.KycOps.Commands.CloseAccountCommand;

public class CloseAccountCommand : IRequest<CloseAccountCommandResult>
{
    public string InvestorId { get; set; }
}

internal class CloseAccountCommandHandler : IRequestHandler<CloseAccountCommand, CloseAccountCommandResult>
{
    private readonly IExchangeRepository<Investor> _investorRepository;
    private readonly IApexService _apexService;
    private readonly IOktaService _oktaService;
    private readonly IDateTimeProvider _dateTimeProvider;

    public CloseAccountCommandHandler(
        IExchangeRepository<Investor> investorRepository,
        IApexService apexService,
        IOktaService oktaService,
        IDateTimeProvider dateTimeProvider)
    {
        _investorRepository = investorRepository;
        _apexService = apexService;
        _oktaService = oktaService;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<CloseAccountCommandResult> Handle(CloseAccountCommand request, CancellationToken cancellationToken)
    {
        var investor = await _investorRepository.GetEntityByIdAsync(request.InvestorId, skipCache: true);
        if (investor.AccountClosedDate.HasValue)
        {
            throw new ValidationException("Account is already closed", new List<ValidationFailure>
            {
                new("Account", "Account is already closed")
            });
        }

        var accounts = await _apexService.GetAccountInfosAsync(investor.OktaId);

        foreach (var account in accounts)
        {
            var positions = await _apexService.GetAccountPositionsAsync(account.AccountId);

            if (positions is null) continue;

            if (positions.Any(e => e.Amount > 0))
            {
                throw new ValidationException("Balance more than zero", new List<ValidationFailure>
                {
                    new("Balance", "Balance more than zero")
                });
            }
        }

        await _oktaService.DeleteUserAsync(investor.OktaId, cancellationToken);

        var apexUser = await _apexService.GetUserInfoAsync(investor.OktaId);
        if (apexUser is not null)
        {
            apexUser.Email += apexUser.Email.Contains("_closed") ? string.Empty : "_closed";
            apexUser.EmailVerified = false;
            await _apexService.SetUserInfoAsync(apexUser);
        }

        var apexAccounts = await _apexService.GetAccountInfosAsync(investor.OktaId, false);
        var apexAccount = apexAccounts?.FirstOrDefault();
        if (apexAccount is not null)
        {
            apexAccount.VerificationLevel = 0;
            await _apexService.UpdateAccountInfoAsync(apexAccount);
        }

        var datetime = _dateTimeProvider.UtcNow;
        investor.AccountClosedDate = datetime;
        await _investorRepository.UpdateEntityAsync(investor);

        return new CloseAccountCommandResult();
    }
}
