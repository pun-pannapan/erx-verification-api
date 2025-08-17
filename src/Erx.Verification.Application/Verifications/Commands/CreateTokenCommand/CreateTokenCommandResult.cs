using System;

namespace Erx.Verification.Application.Verifications.Commands.CreateTokenCommand
{
    public class CreateTokenCommandResult
    {
        public string Token { get; set; }
        public DateTime ExpiresDateTime { get; set; }
    }
}
