using Erx.Verification.Application.KycOps.Commands.ResetVerificationLevelCommand;
using MediatR;
using Quartz;
using Serilog;
using System;
using System.Threading.Tasks;

namespace Erx.Verification.Api.HostedServices
{
    [DisallowConcurrentExecution]
    public class ResetVerificationLevelService : IJob
    {
        private readonly IMediator _mediator;
        private readonly ILogger _logger;
        public ResetVerificationLevelService(IMediator mediator, ILogger logger)
        {
            _logger = logger;
            _mediator = mediator;
        }

        public async Task Execute(IJobExecutionContext context)
        {
            try
            {
                _logger.Debug("Schedule 'ResetVerificationLevelScheduleService' start...");
                await _mediator.Send(new ResetVerificationLevelCommand());
                _logger.Debug("Schedule 'ResetVerificationLevelScheduleService' completed !");
            }
            catch (Exception) { }
        }
    }
}
