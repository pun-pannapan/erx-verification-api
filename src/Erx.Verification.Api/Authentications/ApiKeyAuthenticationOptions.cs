using Microsoft.AspNetCore.Authentication;
using System.Collections.Generic;

namespace Erx.Verification.Api.Authentications
{
    public class ApiKeyAuthenticationOptions : AuthenticationSchemeOptions
    {
        public string ApiKey { get; set; }

        public List<string> HeaderKeys { get; set; }
    }
}
