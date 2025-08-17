using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UpdateSuitabilityTestCommand
{
    public class UpdateSuitabilityTestCommand : UpdateKycApplicationRequest, IRequest<UpdateSuitabilityTestCommandResult>
    {
        public int Number { get; set; }
        public int Score { get; set; }
        public string Question { get; set; }
        public string Answer { get; set; }
    }

    internal class UpdateSuitabilityTestCommandHandler : IRequestHandler<UpdateSuitabilityTestCommand, UpdateSuitabilityTestCommandResult>
    {
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IMediator _mediator;
        private readonly IDateTimeProvider _dateTimeProvider;

        public UpdateSuitabilityTestCommandHandler(
            IVerificationRepository<KycApplication> repository,
            IMediator mediator,
            IDateTimeProvider dateTimeProvider)
        {
            _repository = repository;
            _mediator = mediator;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<UpdateSuitabilityTestCommandResult> Handle(UpdateSuitabilityTestCommand request, CancellationToken cancellationToken)
        {
            var application = await _repository.GetEntityByIdAsync(request.ApplicationId, skipCache: true);
            application.SuitabilityTest ??= new SuitabilityTest();
            application.SuitabilityTest.Questions ??= new List<SuitabilityTestQuestion>();
            var question = new SuitabilityTestQuestion
            {
                Answer = request.Answer,
                Number = request.Number,
                Question = request.Question,
                Score = request.Score
            };

            var currentQuestion = application.SuitabilityTest.Questions.FirstOrDefault(e => e.Number == request.Number);
            if (currentQuestion is not null)
            {
                application.SuitabilityTest.Questions.Remove(currentQuestion);
            }

            application.SuitabilityTest.Questions.Add(question);

            application.SuitabilityTest.LastUpdateDateTime = _dateTimeProvider.UtcNow;

            await _mediator.Send(new UpdateKycApplicationCommand.UpdateKycApplicationCommand
            {
                Application = application,
                NextState = request.NextState
            }, cancellationToken);
            return new UpdateSuitabilityTestCommandResult();
        }
    }
}
