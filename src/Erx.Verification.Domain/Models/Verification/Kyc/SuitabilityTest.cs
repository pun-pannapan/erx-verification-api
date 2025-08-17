using System;
using System.Collections.Generic;

namespace Erx.Verification.Domain.Models.Verification.Kyc
{
    public class SuitabilityTest
    {
        public DateTime LastUpdateDateTime { get; set; }
        public bool IsAcceptedRisk { get; set; }
        public List<SuitabilityTestQuestion> Questions { get; set; }
    }

    public class SuitabilityTestQuestion
    {
        public int Number { get; set; }
        public int Score { get; set; }
        public string Question { get; set; }
        public string Answer { get; set; }
    }
}
