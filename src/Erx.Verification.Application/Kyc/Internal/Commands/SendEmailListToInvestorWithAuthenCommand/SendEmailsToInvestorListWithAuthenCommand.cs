using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using MediatR;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.SendEmailListToInvestorWithAuthenCommand
{
    public class SendEmailListToInvestorWithAuthenCommand : AzureAdHttpContextRequest, IRequest<SendEmailListToInvestorWithAuthenCommandResult>
    {
        public string Subject { get; set; }
        public string Content { get; set; }
        public List<string> EmailList { get; set; }
    }

    internal class SendEmailListToInvestorWithAuthenCommandHandler : IRequestHandler<SendEmailListToInvestorWithAuthenCommand, SendEmailListToInvestorWithAuthenCommandResult>
    {
        private readonly IEmailService _emailService;
        private readonly IConfiguration _configuration;

        public SendEmailListToInvestorWithAuthenCommandHandler(
            IEmailService emailService,
            IConfiguration configuration)
        {
            _emailService = emailService;
            _configuration = configuration;
        }

        public async Task<SendEmailListToInvestorWithAuthenCommandResult> Handle(SendEmailListToInvestorWithAuthenCommand request, CancellationToken cancellationToken)
        {
            if (ValidateAuthorizeRequest(request.Name))
                throw new UnauthorizedAccessException("Unauthorized access");

            foreach (var email in request.EmailList)
            {
                await _emailService.SendEmailAsync(request.Subject, request.Content, email);
            }

            return new SendEmailListToInvestorWithAuthenCommandResult();
        }

        private bool ValidateAuthorizeRequest(string name)
        {
            var emailToolAllowList = _configuration["EmailTool:AllowList"]?.Split(',').Select(p => p.Trim()).ToList();
            return string.IsNullOrWhiteSpace(emailToolAllowList.Where(c => c == name).FirstOrDefault());
        }
    }
}
