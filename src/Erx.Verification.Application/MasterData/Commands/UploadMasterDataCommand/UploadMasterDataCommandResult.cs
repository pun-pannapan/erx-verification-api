using System.Collections.Generic;

namespace Erx.Verification.Application.MasterData.Commands.UploadMasterDataCommand
{
    public class UploadMasterDataCommandResult
    {
        public int Success { get; set; }
        public int Failed { get; set; }
        public List<object> Reasons { get; set; }
    }
}
