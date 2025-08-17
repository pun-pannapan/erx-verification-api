using Erx.Verification.Application.Webhook.Commands.RPRequestCommand;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Interfaces
{
    public interface IRpService
    {
        bool IsValidRequest(string data);

        Task<RpRequestCommandResult> GetSuccessResult(string data);

        Task<RpRequestCommandResult> GetFailResult(string data);
    }
}
