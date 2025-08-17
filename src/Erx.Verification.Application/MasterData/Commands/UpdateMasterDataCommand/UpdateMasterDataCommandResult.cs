using Erx.Verification.Domain.Enums;
using System;
using System.Collections.Generic;

namespace Erx.Verification.Application.MasterData.Commands.UpdateMasterDataCommand
{
    public class UpdateMasterDataCommandResult
    {
        public string Id { get; set; }
        public MasterDataType Type { get; set; }
        public string English { get; set; }
        public string Thai { get; set; }
        public List<string> ParentIds { get; set; }
        public DateTime CreatedDateTime { get; set; }
        public DateTime? ModifiedDateTime { get; set; }
    }
}
