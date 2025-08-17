using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Models.Exchange;
using ERX.Axis.Data;
using MediatR;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Investors.Commands.UpdateRevenueSharingMethodCommand
{
    public class UpdateRevenueSharingMethodCommand : OktaHttpContextRequest, IRequest<UpdateRevenueSharingMethodCommandResult>
    {
        public string RevenueSharingMethod { get; set; }
    }

    internal class UpdateRevenueSharingMethodCommandHandler : IRequestHandler<UpdateRevenueSharingMethodCommand, UpdateRevenueSharingMethodCommandResult>
    {
        private readonly IExchangeRepository<Investor> _investorRepository;
        private readonly IDateTimeProvider _dateTimeProvider;

        public UpdateRevenueSharingMethodCommandHandler(IExchangeRepository<Investor> investorRepository, IDateTimeProvider dateTimeProvider)
        {
            _investorRepository = investorRepository;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<UpdateRevenueSharingMethodCommandResult> Handle(UpdateRevenueSharingMethodCommand request, CancellationToken cancellationToken)
        {
            var revenueSharingMethod = Enum.Parse<RevenueSharingMethod>(request.RevenueSharingMethod);
            var investor = await _investorRepository.GetEntityByIdAsync(request.InvestorId);
            investor.RevenueSharingMethodActivities ??= new List<RevenueSharingMethodActivity>();
            investor.RevenueSharingMethodActivities.Add(new RevenueSharingMethodActivity
            {
                DateTime = _dateTimeProvider.UtcNow,
                RevenueSharingMethod = revenueSharingMethod
            });

            await _investorRepository.UpdateEntityAsync(investor);
            return default;
        }
    }
}
