using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.DataTransferObjects;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using System;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetNdidProcessQuery
{
    public class GetNdidProcessQuery : KycApplicationRequest, IRequest<GetNdidProcessQueryResult>
    {
    }

    internal class GetNdidProcessQueryHandler : IRequestHandler<GetNdidProcessQuery, GetNdidProcessQueryResult>
    {
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IDateTimeProvider _dateTimeProvider;

        public GetNdidProcessQueryHandler(IVerificationRepository<KycApplication> repository, IDateTimeProvider dateTimeProvider)
        {
            _repository = repository;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<GetNdidProcessQueryResult> Handle(GetNdidProcessQuery request, CancellationToken cancellationToken)
        {
            var application = await _repository.GetEntityByIdAsync(request.ApplicationId, skipCache: true);
            if (application == null || application.IdentityThirdParty?.Ndid == null)
            {
                return new GetNdidProcessQueryResult();
            }
            var dateTime = _dateTimeProvider.ThaiTime;

            if (application.IdentityThirdParty.Ndid.TransactionDateTime == null)
                application.IdentityThirdParty.Ndid.TransactionDateTime = dateTime;

            var expireDate = application.IdentityThirdParty.Ndid.TransactionDateTime.Value.AddSeconds(3600);
            var expireAt = (dateTime - expireDate).TotalSeconds >= 0 ? 0 : (int)(expireDate - dateTime).TotalSeconds;

            return new GetNdidProcessQueryResult()
            {
                ReferenceId = application.IdentityThirdParty.Ndid.ReferenceId,
                ERXReferenceId = application.IdentityThirdParty.Ndid.ERXReferenceId,
                IsAcceptedNdidTermsAndConditions = application.IdentityThirdParty.Ndid.IsAcceptedNdidTermsAndConditions,
                RemainingExpireInSecond = expireAt,
                Idp = new IdpResponse()
                {
                    NodeId = application.IdentityThirdParty.Ndid.Idp?.NodeId ?? null,
                    NodeName = application.IdentityThirdParty.Ndid.Idp?.NodeName ?? null,
                    AppName = application.IdentityThirdParty.Ndid.Idp?.AppName ?? null,
                    NodeImage = application.IdentityThirdParty.Ndid.Idp?.NodeImage ?? null,
                    Information = new SupportInformation()
                    {
                        En = application.IdentityThirdParty.Ndid.Idp?.Information?.En ?? null,
                        Th = application.IdentityThirdParty.Ndid.Idp?.Information?.Th ?? null
                    }
                },
                NameSpace = application.IdentityThirdParty.Ndid.NameSpace,
                Identifier = application.IdentityThirdParty.Ndid.Identifier,
                RequestId = application.IdentityThirdParty.Ndid.RequestId,
                RequestMessage = new NdidMessageResponse()
                {
                    Th = application.IdentityThirdParty.Ndid.RequestMessage?.Th ?? null,
                    En = application.IdentityThirdParty.Ndid.RequestMessage?.En ?? null
                },
                Status = new NdidStatusResponse()
                {
                    StatusCode = application.IdentityThirdParty.Ndid.Status,
                    StatusNameDisplay = application.IdentityThirdParty.Ndid.StatusNameDisplay,
                    Message = new NdidMessageResponse()
                    {
                        Th = application.IdentityThirdParty?.Ndid?.ErrorMessage?.Th ?? default(string),
                        En = application.IdentityThirdParty?.Ndid?.ErrorMessage?.En ?? default(string),
                    }
                },
                TransactionDateTime = application.IdentityThirdParty.Ndid.TransactionDateTime
            };
        }
    }
}
