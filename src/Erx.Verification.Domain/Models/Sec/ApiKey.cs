using Erx.Verification.Domain.Attributes;
using System;
using System.Collections.Generic;

namespace Erx.Verification.Domain.Models.Sec
{
    [ContainerName("api-key")]
    public class ApiKey : IBaseModel
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public bool IsDeleted { get; set; }
        public List<string> Tokens { get; set; }
        public List<string> Claims { get; set; }
        public DateTime CreatedDateTime { get; set; }
        public DateTime? LastActivityDateTime { get; set; }
    }
}
