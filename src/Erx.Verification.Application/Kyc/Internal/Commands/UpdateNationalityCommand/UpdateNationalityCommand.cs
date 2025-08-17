using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Cosnstant;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.Kyc;
using Erx.Verification.Domain.Models.Verification.MasterData;
using ERX.Axis.Data;
using MediatR;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Investor = Erx.Verification.Domain.Models.Exchange.Investor;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UpdateNationalityCommand
{
    public class
        UpdateNationalityCommand : UpdateKycApplicationRequest, IRequest<UpdateNationalityCommandResult>
    {
        public string NationalityId { get; set; }
        public string AccreditedInvestorType { get; set; }
    }

    internal class UpdateNationalityCommandHandler : IRequestHandler<UpdateNationalityCommand, UpdateNationalityCommandResult>
    {
        private readonly IVerificationRepository<KycApplication> _verificationRepository;
        private readonly IMasterDataRepository<NationalityMasterData> _masterDataRepository;
        private readonly IExchangeRepository<Investor> _investorRepository;
        private readonly IMediator _mediator;

        public UpdateNationalityCommandHandler(
            IVerificationRepository<KycApplication> verificationRepository,
            IExchangeRepository<Investor> investorRepository,
            IMediator mediator,
            IMasterDataRepository<NationalityMasterData> masterDataRepository)
        {
            _verificationRepository = verificationRepository;
            _investorRepository = investorRepository;
            _mediator = mediator;
            _masterDataRepository = masterDataRepository;
        }

        public async Task<UpdateNationalityCommandResult> Handle(UpdateNationalityCommand request, CancellationToken cancellationToken)
        {
            var application = await _verificationRepository.GetEntityByIdAsync(request.ApplicationId, skipCache: true);
            var nationality = await _masterDataRepository.GetEntityByIdAsync(request.NationalityId, nameof(MasterDataType.Nationality));

            //update application
            application.Nationality = nationality;
            application.AccreditedInvestorType = request.AccreditedInvestorType;
            application.InvestorType = nationality.IsThai
                ? CustomerType.IndividualInvestorDomestic.ToString()
                : CustomerType.IndividualInvestorForeign.ToString();

            await _mediator.Send(new UpdateKycApplicationCommand.UpdateKycApplicationCommand
            {
                Application = application,
                NextState = request.NextState
            }, cancellationToken);

            //update investor new flow
            var investor = (await _investorRepository.QueryAsync(c => c.OktaId == application.OktaId)).FirstOrDefault();
            if (investor != null)
            {
                investor.Nationality = InvestorApplicationNationalityMapping.NationalMapping.TryGetValue(application.Nationality.English, out var v) ? v : string.Equals(application.Nationality.English, "Thai",
                    StringComparison.InvariantCultureIgnoreCase)
                    ? "Thailand"
                    : application.Nationality.English;

                await _investorRepository.UpdateEntityAsync(investor);
            }

            return new UpdateNationalityCommandResult();
        }
    }
}
