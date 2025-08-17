using System.Collections.Generic;

namespace Erx.Verification.Application.MasterData.Commands.UploadSecWalletFlagCommand
{
    public class UploadSecWalletFlagCommandResult
    {
        public int Created { get; set; }
        public int Updated { get; set; }
        public int Unchanged { get; set; }
        public int Failed { get; set; }
        public List<object> Reasons { get; set; }
    }
}
