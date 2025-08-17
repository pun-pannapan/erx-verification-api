using Erx.Verification.Domain.Attributes;
using System;

namespace Erx.Verification.Domain.Models.Sec
{
    [ContainerName("token-passphrases")]
    public class TokenPassphrase : IBaseModel
    {
        public string Id { get; set; }

        [PartitionKey]
        public string Passphrase { get; set; }

        public DateTime CreatedDateTime { get; set; }
    }
}
