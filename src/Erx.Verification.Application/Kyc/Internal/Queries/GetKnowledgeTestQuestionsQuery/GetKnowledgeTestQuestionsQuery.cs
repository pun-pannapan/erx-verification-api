using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Models.Verification.KnowledgeTest;
using Erx.Verification.Domain.Models.Verification.Kyc;
using Erx.Verification.Domain.Models.Verification.MasterData;
using MediatR;
using Serilog;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetKnowledgeTestQuestionsQuery
{
    public class GetKnowledgeTestQuestionsQuery : KycApplicationRequest, IRequest<GetKnowledgeTestQuestionsQueryResult>
    {
    }

    internal class GetKnowledgeTestQueryHandler : IRequestHandler<GetKnowledgeTestQuestionsQuery, GetKnowledgeTestQuestionsQueryResult>
    {
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IVerificationRepository<KnowledgeTestQuestion> _knowledgeRepository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly ILogger _logger;
        private readonly ICache _cache;

        public GetKnowledgeTestQueryHandler(
            IVerificationRepository<KycApplication> repository,
            IVerificationRepository<KnowledgeTestQuestion> knowledgeRepository,
        IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> masterDataRepository,
            IMasterDataRepository<SubDistrictMasterData> subDistrictRepository,
            IDateTimeProvider dateTimeProvider,
            ILogger logger,
            ICache cache)
        {
            _repository = repository;
            _knowledgeRepository = knowledgeRepository;
            _dateTimeProvider = dateTimeProvider;
            _logger = logger;
            _cache = cache;
        }

        public async Task<GetKnowledgeTestQuestionsQueryResult> Handle(GetKnowledgeTestQuestionsQuery request, CancellationToken cancellationToken)
        {
            var key = $"{nameof(GetKnowledgeTestQueryHandler)}.{request.InvestorGuid}";
            var applicationId = await _cache.KeyExistsAsync(key) ? await _cache.GetRecordAsync<string>(key) : null;
            var application = string.IsNullOrEmpty(applicationId)
                ? (await _repository.QueryDefinitionAsync(e =>
                        e.Where(f => f.InvestorId == request.InvestorGuid)
                            .OrderByDescending(f => f.LastUpdateDateTime),
                    cancellationToken)).FirstOrDefault()
                : await _repository.GetEntityByIdAsync(applicationId);
            if (application is not null)
            {
                await _cache.SetRecordAsync(key, application.Id, TimeSpan.FromMinutes(10));
            }
            var questions = await _knowledgeRepository.QueryAsync();
            var lastQuestions = questions.ToList().OrderByDescending(q => q.QuestionFormId).FirstOrDefault();
            return new GetKnowledgeTestQuestionsQueryResult
            {
                questions = lastQuestions
            };
        }
    }
}
