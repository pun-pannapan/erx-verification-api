using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.KycOps.Commands.CompleteKycApplicationCommand;
using Erx.Verification.Application.KycOps.Commands.IdentityCheckCommand;
using Erx.Verification.Application.KycOps.Commands.RiskLevelCheckCommand;
using Erx.Verification.Domain.QueueObjects;
using MediatR;
using Microsoft.Extensions.Hosting;
using Serilog;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Api.HostedServices
{
    public class IdentityCheckChannel : BackgroundService
    {
        private readonly ILogger _logger;
        private readonly IMediator _mediator;
        private readonly IBackgroundQueueService<IdentityCheckModel> _identityCheckService;

        public IdentityCheckChannel(
            ILogger logger,
            IMediator mediator,
            IBackgroundQueueService<IdentityCheckModel> identityCheckService)
        {
            _logger = logger;
            _mediator = mediator;
            _identityCheckService = identityCheckService;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested && await _identityCheckService.WaitToReadAsync(stoppingToken))
            {
                var model = await _identityCheckService.ReadAsync(stoppingToken);
                try
                {
                    var identityResult = await _mediator.Send(new IdentityCheckCommand
                    {
                        ApplicationId = model.ApplicationId
                    }, stoppingToken);

                    if (!identityResult.IsSuccess) continue;
                    await Task.Delay(1000, stoppingToken);
                    var riskLevelResult = await _mediator.Send(new RiskLevelCheckCommand
                    {
                        ApplicationId = model.ApplicationId
                    }, stoppingToken);

                    if (!riskLevelResult.IsSuccess) continue;
                    await Task.Delay(1000, stoppingToken);
                    var completeKycResult = await _mediator.Send(new CompleteKycApplicationCommand
                    {
                        ApplicationId = model.ApplicationId
                    }, stoppingToken);
                }
                catch (Exception e)
                {
                    _logger.Error(e, "External identity queue exception {ApplicationId}", model.ApplicationId);
                }
            }
        }
    }
}
