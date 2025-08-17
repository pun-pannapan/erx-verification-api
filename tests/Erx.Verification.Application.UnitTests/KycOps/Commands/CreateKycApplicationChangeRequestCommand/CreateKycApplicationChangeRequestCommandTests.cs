using Autofac.Extras.Moq;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.KycOps.Commands.CreateKycApplicationChangeRequestCommand;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.ChangeRequest;
using Erx.Verification.Domain.Models.Verification.Kyc;
using Erx.Verification.Domain.Models.Verification.MasterData;
using FluentAssertions;
using Moq;
using NUnit.Framework;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.UnitTests.KycOps.Commands.CreateKycApplicationChangeRequestCommand
{
    internal class CreateKycApplicationChangeRequestCommandTests
    {
        private AutoMock _mock;
        private CreateKycApplicationChangeRequestCommandHandler _sut;

        [SetUp]
        public void Setup()
        {
            _mock = AutoMock.GetLoose();
            _sut = _mock.Create<CreateKycApplicationChangeRequestCommandHandler>();
        }

        [Test]
        public async Task Test1()
        {
            // Arrange
            var request = new Application.KycOps.Commands.CreateKycApplicationChangeRequestCommand.CreateKycApplicationChangeRequestCommand
            {
                Name = "Operation Staff",
                Id = "1",
                GeneralInformation = new GeneralInformationChangeRequest
                {
                    TitleId = "TitleId",
                    TitleDescription = "TitleDescription",
                    DateOfBirth = "2001-01-01",
                    EmailAddress = "test@test.com",
                    FirstNameEnglish = "FirstNameEnglish",
                    LastNameEnglish = "LastNameEnglish",
                    MiddleNameEnglish = "MiddleNameEnglish",
                    FirstNameThai = "FirstNameThai",
                    LastNameThai = "LastNameThai",
                    MiddleNameThai = "MiddleNameThai",
                    NationalityId = "NationalityId"
                }
            };

            var datetime = DateTime.UtcNow;
            _mock.Mock<IDateTimeProvider>()
                .Setup(e => e.UtcNow)
                .Returns(datetime);

            _mock.Mock<IVerificationRepository<KycApplication>>()
                .SetupSequence(e => e.GetEntityByIdAsync(request.Id, null, false))
                .ReturnsAsync(Application)
                .ReturnsAsync(Application);

            _mock.Mock<IMasterDataRepository<TitleMasterData>>()
                .Setup(e => e.GetEntityWithDescriptionAsync(
                    request.GeneralInformation.TitleId,
                    MasterDataType.Title,
                    request.GeneralInformation.TitleDescription,
                    null))
                .ReturnsAsync(new MasterDataWithDescription
                {
                    Id = request.GeneralInformation.TitleId,
                    Description = request.GeneralInformation.TitleDescription
                });

            _mock.Mock<IMasterDataRepository<NationalityMasterData>>()
                .Setup(e => e.GetEntityByIdAsync(request.GeneralInformation.NationalityId, null, false))
                .ReturnsAsync(new NationalityMasterData
                {
                    Id = request.GeneralInformation.NationalityId
                });

            _mock.Mock<IVerificationRepository<KycApplicationChangeRequest>>()
                .Setup(e => e.CreateEntityAsync(It.IsNotNull<KycApplicationChangeRequest>()))
                .Returns(Task.CompletedTask);

            // Act
            var result = await _sut.Handle(request, CancellationToken.None);

            // Assert
            _mock.Mock<IVerificationRepository<KycApplicationChangeRequest>>()
                .Verify(_ => _.CreateEntityAsync(It.Is<KycApplicationChangeRequest>(e => VerifyTest1(e, datetime, request))));
        }

        private static bool VerifyTest1(
            KycApplicationChangeRequest changeRequest,
            DateTime datetime,
            Application.KycOps.Commands.CreateKycApplicationChangeRequestCommand.CreateKycApplicationChangeRequestCommand request)
        {
            changeRequest.Status.Should().Be(ChangeRequestStatus.Pending);
            changeRequest.CreatedDateTime.Should().Be(datetime);
            changeRequest.LastUpdatedDateTime.Should().Be(datetime);
            changeRequest.UpdatedStatusBy.Should().Be(request.Name);
            changeRequest.RequestedBy.Should().Be(request.Name);
            changeRequest.PartitionKey.Should().Be(request.Id);
            changeRequest.Id.Should().HaveLength(32);

            changeRequest.Before.Id.Should().Be(changeRequest.After.Id);

            return true;
        }

        private static KycApplication Application => new()
        {
            Id = null,
            InvestorId = null,
            OktaId = null,
            IsXdInvestor = false,
            State = KycState.NotStarted,
            SubmittedDateTime = null,
            DateOfBirth = default,
            Title = null,
            FirstNameEnglish = null,
            FirstNameThai = null,
            MiddleNameEnglish = null,
            MiddleNameThai = null,
            LastNameEnglish = null,
            LastNameThai = null,
            EmailAddress = null,
            SelfieReferenceId = null,
            RejectReason = null,
            Nationality = null,
            AccreditedInvestorType = null,
            AccreditedInvestorStatus = IdentityStatus.NotStarted,
            Passport = null,
            NationalIdCard = null,
            Address = null,
            Occupation = null,
            Family = null,
            Fatca = null,
            SuitabilityTest = null,
            CreatedDateTime = default,
            LastUpdateDateTime = default,
            IsAcceptedTermsAndConditions = false,
            AcceptedTermsAndConditionsDateTime = default,
            RiskLevel3 = null,
            Dopa = null,
            Led = null,
            ComplyAdvantage = null,
            MatiVerification = null,
            IsInvestorUpdated = false
        };
    }
}
