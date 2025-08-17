using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using MediatR;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.SendEmailListToInvestorCommand
{
    public class SendEmailListToInvestorCommand : IRequest<SendEmailListToInvestorCommandResult>
    {
        public string Subject { get; set; }
        public string Content { get; set; }
        public string Name { get; set; }
        public List<string> EmailList { get; set; }
    }

    internal class SendEmailListToInvestorCommandHandler : IRequestHandler<SendEmailListToInvestorCommand, SendEmailListToInvestorCommandResult>
    {
        private readonly IEmailService _emailService;
        private readonly IConfiguration _configuration;

        public SendEmailListToInvestorCommandHandler(
            IEmailService emailService,
            IConfiguration configuration)
        {
            _emailService = emailService;
            _configuration = configuration;
        }

        public async Task<SendEmailListToInvestorCommandResult> Handle(SendEmailListToInvestorCommand request, CancellationToken cancellationToken)
        {
            if (ValidateAuthorizeRequest(request.Name))
                throw new UnauthorizedAccessException("Unauthorized access");

            foreach (var email in request.EmailList)
            {
                await _emailService.SendEmailAsync(request.Subject, request.Content, email);
            }

            return new SendEmailListToInvestorCommandResult();
        }

        private bool ValidateAuthorizeRequest(string name)
        {
            var emailToolAllowList = _configuration["EmailTool:AllowList"]?.Split(',').Select(p => p.Trim()).ToList();
            return string.IsNullOrWhiteSpace(emailToolAllowList.Where(c => c == name).FirstOrDefault());
        }
    }
}
