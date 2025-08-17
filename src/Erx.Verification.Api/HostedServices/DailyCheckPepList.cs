using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PepList.Commands.CheckPepListCommand;
using MediatR;
using Quartz;
using System.Threading;
using System.Threading.Tasks;

namespace Blockchain.Publish.Api.ScheduleJobs;

public class DailyCheckPepList : IJob
{
    private readonly IMediator _mediator;
    private readonly IDateTimeProvider _dateTimeProvider;

    public DailyCheckPepList(IMediator mediator, IDateTimeProvider dateTimeProvider)
    {
        _mediator = mediator;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        var date = _dateTimeProvider.UtcNow.ToString("yyyy-MM-dd");
        var cancellationToken = new CancellationToken();
        await _mediator.Send(new CheckPepListCommand
        {
            Date = date
        }, cancellationToken);
    }
}
