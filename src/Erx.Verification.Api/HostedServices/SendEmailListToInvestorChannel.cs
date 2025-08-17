using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.Kyc.Internal.Commands.SendEmailListToInvestorCommand;
using Erx.Verification.Domain.QueueObjects;
using MediatR;
using Microsoft.Extensions.Hosting;
using Serilog;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Api.HostedServices
{
    public class SendEmailListToInvestorChannel : BackgroundService
    {
        private readonly ILogger _logger;
        private readonly IMediator _mediator;
        private readonly IBackgroundQueueService<SendEmailListToInvestorModel> _sendEmailToInvestorChannel;

        public SendEmailListToInvestorChannel(
            ILogger logger,
            IMediator mediator,
            IBackgroundQueueService<SendEmailListToInvestorModel> sendEmailToInvestorChannel)
        {
            _logger = logger;
            _mediator = mediator;
            _sendEmailToInvestorChannel = sendEmailToInvestorChannel;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested && await _sendEmailToInvestorChannel.WaitToReadAsync(stoppingToken))
            {
                var model = await _sendEmailToInvestorChannel.ReadAsync(stoppingToken);
                try
                {
                    await _mediator.Send(new SendEmailListToInvestorCommand
                    {
                        Content = model.Content,
                        Subject = model.Subject,
                        EmailList = model.EmailList,
                        Name = model.Name
                    }, stoppingToken);
                }
                catch (Exception e)
                {
                    _logger.Error(e, "Send email list to investor queue exception");
                }
            }
        }
    }
}
