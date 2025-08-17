using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PassportValidate.Commands.PassportValidateCommand;
using MediatR;
using Quartz;
using Serilog;
using System.Threading;
using System.Threading.Tasks;

namespace Blockchain.Publish.Api.ScheduleJobs;

public class PassportValidateChannel : IJob
{
    private readonly IMediator _mediator;
    private readonly ILogger _logger;
    public PassportValidateChannel(IMediator mediator, IDateTimeProvider dateTimeProvider, ILogger logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        var cancellationToken = new CancellationToken();
        var result = await _mediator.Send(new PassportValidateCommand(), cancellationToken);
        _logger.Information("PassportValidateChannel Run Log:{0}", result.ToString());
    }
}
