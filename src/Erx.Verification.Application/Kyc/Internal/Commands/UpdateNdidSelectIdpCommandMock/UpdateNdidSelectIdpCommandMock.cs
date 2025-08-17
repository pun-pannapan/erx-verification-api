using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Cosnstant;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Exchange;
using Erx.Verification.Domain.Models.Verification;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using Org.BouncyCastle.Security;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UpdateNdidSelectIdpCommandMock
{
    public class UpdateNdidSelectIdpCommandMock : UpdateKycApplicationRequest, IRequest<UpdateNdidSelectIdpCommandResultMock>
    {
        public string NodeId { get; set; }
    }

    internal class UpdateNdidSelectIdpCommandMockHandler : IRequestHandler<UpdateNdidSelectIdpCommandMock, UpdateNdidSelectIdpCommandResultMock>
    {
        private readonly IVerificationRepository<KycApplication> _kycRepository;
        private readonly IVerificationRepository<Idp> _idpRepository;
        private readonly IExchangeRepository<InvestorV2> _investorV2Repository;
        private readonly IApexService _apexService;
        private readonly IMediator _mediator;
        private readonly IDateTimeProvider _dateTimeProvider;

        public UpdateNdidSelectIdpCommandMockHandler(IVerificationRepository<KycApplication> kycRepository, IVerificationRepository<Idp> idpRepository, IExchangeRepository<InvestorV2> investorV2Repository, IApexService apexService, IMediator mediator, IDateTimeProvider dateTimeProvider)
        {
            _kycRepository = kycRepository;
            _idpRepository = idpRepository;
            _investorV2Repository = investorV2Repository;
            _apexService = apexService;
            _mediator = mediator;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<UpdateNdidSelectIdpCommandResultMock> Handle(UpdateNdidSelectIdpCommandMock request, CancellationToken cancellationToken)
        {

            var application = await _kycRepository.GetEntityByIdAsync(request.ApplicationId, skipCache: true);

            if (application.IdentityThirdParty == null)
            {
                application.IdentityThirdParty = new IdentityThirdParty();
                application.IdentityThirdParty.Ndid = new Ndid();
            }

            if (application.NationalIdCard == null)
            {
                throw new InvalidParameterException("Require Thai NationalId Card To Proceed");
            }

            var ndid = (await _idpRepository.QueryAsync(c => c.NodeId == request.NodeId)).FirstOrDefault();

            var datetime = _dateTimeProvider.ThaiTime;
            var ticks = datetime.Ticks.ToString();

            var identityThirdParty = application.IdentityThirdParty;
            identityThirdParty.Ndid.Idp = ndid;
            identityThirdParty.Ndid.Identifier = application.NationalIdCard.IdCardNumber != default(string) ? application.NationalIdCard.IdCardNumber.Replace(" ", "") : default(string);
            identityThirdParty.Ndid.ReferenceId = $"ERX{ticks}";
            identityThirdParty.Ndid.NameSpace = "citizen_id";
            //TODO update request id field mustbe null this field is for ndid requestID
            identityThirdParty.Ndid.RequestId = Guid.NewGuid().ToString();
            identityThirdParty.Ndid.RequestMessage = new NdidMessage() { Th = "ส่งคำขอจาก ERX", En = "Create Request From ERX" };
            identityThirdParty.Ndid.Status = NdidStatusCode.Success;
            identityThirdParty.Ndid.StatusNameDisplay = NdidStatusDisplayName.Success;
            identityThirdParty.Ndid.StatusName = nameof(NdidStatus.Completed);
            identityThirdParty.Ndid.StatusNdid = nameof(NdidStatus.Completed);
            identityThirdParty.Ndid.TransactionDateTime = datetime;
            application.IdentityThirdParty = identityThirdParty;
            application.CurrentVerificationLevel = 1;

            await _mediator.Send(new UpdateKycApplicationCommand.UpdateKycApplicationCommand
            {
                Application = application,
                NextState = request.NextState
            }, cancellationToken);

            await UpdateVerificationLevel(request.OktaId, identityThirdParty);

            return new UpdateNdidSelectIdpCommandResultMock();
        }

        private async Task UpdateVerificationLevel(string oktaId, IdentityThirdParty identityThirdParty)
        {
            var investorV2 = (await _investorV2Repository.QueryDefinitionAsync(i => i.Where(c => c.OktaId == oktaId))).FirstOrDefault();

            if (investorV2 != null)
            {
                investorV2.IdentityThirdParty = identityThirdParty;
                investorV2.ApexPrimaryAccountVerificationLevel = 1;
                await _investorV2Repository.UpdateEntityAsync(investorV2);
            }
        }
    }
}
