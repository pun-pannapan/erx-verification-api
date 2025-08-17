using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.Kyc.Internal.Queries.GetActiveInvestorEmailQuery;
using Erx.Verification.Application.PipelineBehaviors;
using MediatR;
using Microsoft.Extensions.Configuration;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.SendEmailToAllInvestorCommand
{
    public class SendEmailToAllInvestorCommand : IRequest<SendEmailToAllInvestorCommandResult>
    {
        public string Subject { get; set; }
        public string Content { get; set; }
        public string Name { get; set; }
    }

    internal class SendEmailToAllInvestorCommandHandler : IRequestHandler<SendEmailToAllInvestorCommand, SendEmailToAllInvestorCommandResult>
    {
        private readonly IEmailService _emailService;
        private readonly IMediator _mediator;
        private readonly IConfiguration _configuration;

        public SendEmailToAllInvestorCommandHandler(IEmailService emailService,
                                                    IMediator mediator,
                                                    IConfiguration configuration)
        {
            _emailService = emailService;
            _mediator = mediator;
            _configuration = configuration;
        }

        public async Task<SendEmailToAllInvestorCommandResult> Handle(SendEmailToAllInvestorCommand request, CancellationToken cancellationToken)
        {
            if (ValidateAuthorizeRequest(request.Name))
                throw new UnauthorizedAccessException("Unauthorized access");

            var emails = await _mediator.Send(new GetActiveInvestorEmailQuery(), cancellationToken);

            foreach (var email in emails.Emails)
            {
                await _emailService.SendEmailAsync(request.Subject, request.Content, email);
            }

            return new SendEmailToAllInvestorCommandResult();
        }

        private bool ValidateAuthorizeRequest(string name)
        {
            var emailToolAllowList = _configuration["EmailTool:AllowList"]?.Split(',').Select(p => p.Trim()).ToList();
            return string.IsNullOrWhiteSpace(emailToolAllowList.Where(c => c == name).FirstOrDefault());
        }
    }
}
