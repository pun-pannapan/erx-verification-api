using System;

namespace Erx.Verification.Application.ApiKey.Commands.CreateApiKeyCommand
{
    public class CreateApiKeyCommandResult
    {
        public string ApiKey { get; set; }
        public string Name { get; set; }
        public DateTime CreatedDateTime { get; set; }
    }
}
