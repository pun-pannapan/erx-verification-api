using System.Collections.Generic;

namespace Erx.Verification.Application.Kyc.External.Commands.KycIntegrationCommand
{
    public class SuitabilityTest
    {
        public bool IsAcceptedRisk { get; set; }
        public List<SuitabilityQuestion> SuitabilityQuestions { get; set; }
    }
}
