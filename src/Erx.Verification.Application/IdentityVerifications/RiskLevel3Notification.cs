using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using System.Collections.Generic;

namespace Erx.Verification.Application.IdentityVerifications
{
    public class RiskLevel3Notification : INotification
    {
        public KycApplication Application { get; set; }
        public List<Reason> Reasons { get; set; }
    }
}
