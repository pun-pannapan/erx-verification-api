using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Okta.Commands.UpdateLoyaltySettingCommand
{
    public class UpdateLoyaltySettingCommand : OktaHttpContextRequest, IRequest<UpdateLoyaltySettingCommandResult>
    {
        public bool LoyaltyEnabled { get; set; }
    }

    internal class UpdateLoyaltySettingCommandHandler : IRequestHandler<UpdateLoyaltySettingCommand, UpdateLoyaltySettingCommandResult>
    {
        private readonly IApexService _apexService;
        private readonly IMySqlRepository _mySqlRepository;

        public UpdateLoyaltySettingCommandHandler(IApexService apexService, IMySqlRepository mySqlRepository)
        {
            _apexService = apexService;
            _mySqlRepository = mySqlRepository;
        }

        public async Task<UpdateLoyaltySettingCommandResult> Handle(UpdateLoyaltySettingCommand request, CancellationToken cancellationToken)
        {
            var accountInformation = await _mySqlRepository.GetAccountInformationAsync(request.OktaId);

            await _apexService.LoyaltyEnable(accountInformation.AccountId, accountInformation.AccountName, request.LoyaltyEnabled);

            await _mySqlRepository.GetAccountInformationAsync(request.OktaId, false);

            return new UpdateLoyaltySettingCommandResult { LoyaltyEnabled = request.LoyaltyEnabled };
        }
    }
}
