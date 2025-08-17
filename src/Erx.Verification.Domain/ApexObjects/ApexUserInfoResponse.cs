using System;

namespace Erx.Verification.Domain.ApexObjects
{
    public class ApexUserInfoResponse
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string PendingEmailCode { get; set; }
        public bool EmailVerified { get; set; }
        public int AccountId { get; set; }
        public DateTime DateTimeCreated { get; set; }
        public int AffiliateId { get; set; }
        public int RefererId { get; set; }
        public int OMSId { get; set; }
        public bool Use2FA { get; set; }
        public string Salt { get; set; }
        public DateTime PendingCodeTime { get; set; }
        public bool Locked { get; set; }
        public DateTime LockedTime { get; set; }
        public int NumberOfFailedAttempt { get; set; }
        public bool MarginBorrowerEnabled { get; set; }
        public bool MarginAcquisitionHalt { get; set; }
        public int OperatorId { get; set; }
    }
}
