using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetSuitabilityTestQuery
{
    public class GetSuitabilityTestQuery : KycApplicationRequest, IRequest<GetSuitabilityTestQueryResult>
    {
        public int Number { get; set; }
    }

    internal class GetSuitabilityTestQueryHandler : IRequestHandler<GetSuitabilityTestQuery, GetSuitabilityTestQueryResult>
    {
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IDateTimeProvider _dateTimeProvider;

        public GetSuitabilityTestQueryHandler(IVerificationRepository<KycApplication> repository, IDateTimeProvider dateTimeProvider)
        {
            _repository = repository;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<GetSuitabilityTestQueryResult> Handle(GetSuitabilityTestQuery request, CancellationToken cancellationToken)
        {
            var application = await _repository.GetEntityByIdAsync(request.ApplicationId);
            var age = _dateTimeProvider.UtcNow.Year - application.DateOfBirth.Year;
            var question = application.SuitabilityTest?.Questions?.FirstOrDefault(e => e.Number == request.Number);
            return question switch
            {
                null when request.Number == 1 => new GetSuitabilityTestQueryResult
                {
                    Score = age switch
                    {
                        >= 60 => 1,
                        >= 45 and <= 59 => 2,
                        >= 35 and <= 44 => 3,
                        < 35 => 4,
                    }
                },
                null => new GetSuitabilityTestQueryResult(),
                _ => new GetSuitabilityTestQueryResult
                {
                    Score = question.Score,
                    Answer = question.Answer,
                    Number = question.Number,
                    Question = question.Question
                }
            };
        }
    }
}
