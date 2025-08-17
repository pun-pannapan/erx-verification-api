using Erx.Verification.Domain.Models.Verification.Kyc;
using System.Collections.Generic;

namespace Erx.Verification.Application.KycOps.Commands.MapInvestorToKycApplicationCommand
{
    public class MapInvestorToKycApplicationCommandResult
    {
        public List<KycApplication> Applications { get; set; }
    }
}
