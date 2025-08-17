using Autofac.Extras.Moq;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.KycOps.Queries.GetKycApplicationsQuery;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.Kyc;
using FluentAssertions;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.UnitTests.KycOps.Queries
{
    internal class GetKycApplicationsQueryTests
    {
        private AutoMock _mock;
        private GetKycApplicationsQueryHandler _sut;

        [SetUp]
        public void Setup()
        {
            _mock = AutoMock.GetLoose();
            _sut = _mock.Create<GetKycApplicationsQueryHandler>();
        }

        [Test]
        public async Task GetAllPendingApplications()
        {
            // Arrange
            _mock.Mock<IVerificationRepository<KycApplication>>()
                .Setup(e => e.QueryDefinitionAsync(
                    It.IsAny<Func<IOrderedQueryable<KycApplication>, IQueryable<KycApplication>>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<KycApplication>
                {
                    new()
                    {
                        IsInvestorUpdated = true,
                        Dopa = new IdentityVerification { Status = IdentityStatus.Completed },
                        Led = new IdentityVerification { Status = IdentityStatus.Completed },
                        AccreditedInvestorStatus = IdentityStatus.Completed,
                        RiskLevel3 = new RiskLevel3 { Status = IdentityStatus.Completed },
                        ComplyAdvantage = new IdentityVerification { Status = IdentityStatus.Completed },
                        MatiVerification = new MatiVerification { Status = IdentityStatus.Completed },
                        Fatca = new Fatca
                        {
                            IsPermanentResident = false,
                            IsSurrenderedCitizenship = false,
                            IsUsCitizen = false,
                            IsUsTaxPayer = false
                        },
                        Id = "1",
                        InvestorId = Guid.NewGuid().ToString("N"),
                    },
                    new()
                    {
                        IsInvestorUpdated = true,
                        Dopa = new IdentityVerification { Status = IdentityStatus.NotRequired },
                        Led = new IdentityVerification { Status = IdentityStatus.Completed },
                        AccreditedInvestorStatus = IdentityStatus.Completed,
                        RiskLevel3 = new RiskLevel3 { Status = IdentityStatus.Completed },
                        ComplyAdvantage = new IdentityVerification { Status = IdentityStatus.Completed },
                        MatiVerification = new MatiVerification { Status = IdentityStatus.Completed },
                        Fatca = new Fatca
                        {
                            IsPermanentResident = false,
                            IsSurrenderedCitizenship = false,
                            IsUsCitizen = false,
                            IsUsTaxPayer = false
                        },
                        Id = "2",
                        InvestorId = Guid.NewGuid().ToString("N"),
                    },
                    //new()
                    //{
                    //    IsInvestorUpdated = true,
                    //    Dopa = new IdentityVerification { Status = IdentityStatus.NotStarted },
                    //    Led = new IdentityVerification { Status = IdentityStatus.Completed },
                    //    AccreditedInvestorStatus = IdentityStatus.Completed,
                    //    RiskLevel3 = new RiskLevel3 { Status = IdentityStatus.Completed },
                    //    ComplyAdvantage = new IdentityVerification { Status = IdentityStatus.Completed },
                    //    MatiVerification = new MatiVerification { Status = IdentityStatus.Completed },
                    //    Fatca = new Fatca
                    //    {
                    //        IsPermanentResident = false,
                    //        IsSurrenderedCitizenship = false,
                    //        IsUsCitizen = false,
                    //        IsUsTaxPayer = false
                    //    },
                    //    Id = Guid.NewGuid().ToString("N"),
                    //    InvestorId = Guid.NewGuid().ToString("N"),
                    //},
                    //new()
                    //{
                    //    IsInvestorUpdated = true,
                    //    Dopa = new IdentityVerification { Status = IdentityStatus.Error },
                    //    Led = new IdentityVerification { Status = IdentityStatus.Completed },
                    //    AccreditedInvestorStatus = IdentityStatus.Completed,
                    //    RiskLevel3 = new RiskLevel3 { Status = IdentityStatus.Completed },
                    //    ComplyAdvantage = new IdentityVerification { Status = IdentityStatus.Completed },
                    //    MatiVerification = new MatiVerification { Status = IdentityStatus.Completed },
                    //    Fatca = new Fatca
                    //    {
                    //        IsPermanentResident = false,
                    //        IsSurrenderedCitizenship = false,
                    //        IsUsCitizen = false,
                    //        IsUsTaxPayer = false
                    //    },
                    //    Id = Guid.NewGuid().ToString("N"),
                    //    InvestorId = Guid.NewGuid().ToString("N"),
                    //},
                    //new()
                    //{
                    //    IsInvestorUpdated = true,
                    //    Dopa = new IdentityVerification { Status = IdentityStatus.InvalidIdentity },
                    //    Led = new IdentityVerification { Status = IdentityStatus.Completed },
                    //    AccreditedInvestorStatus = IdentityStatus.Completed,
                    //    RiskLevel3 = new RiskLevel3 { Status = IdentityStatus.Completed },
                    //    ComplyAdvantage = new IdentityVerification { Status = IdentityStatus.Completed },
                    //    MatiVerification = new MatiVerification { Status = IdentityStatus.Completed },
                    //    Fatca = new Fatca
                    //    {
                    //        IsPermanentResident = false,
                    //        IsSurrenderedCitizenship = false,
                    //        IsUsCitizen = false,
                    //        IsUsTaxPayer = false
                    //    },
                    //    Id = Guid.NewGuid().ToString("N"),
                    //    InvestorId = Guid.NewGuid().ToString("N"),
                    //},
                }.AsQueryable);

            // Act
            var result = await _sut.Handle(new GetKycApplicationsQuery
            {
                Page = 1,
                PageSize = 10
            }, CancellationToken.None);

            // Assert
            result.Applications.Count.Should().Be(3);
        }

        [Test]
        public async Task GetOnlyIncompleteApplications()
        {
            // Arrange
            _mock.Mock<IVerificationRepository<KycApplication>>()
                .Setup(e => e.QueryDefinitionAsync(
                    It.IsAny<Func<IOrderedQueryable<KycApplication>, IQueryable<KycApplication>>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<KycApplication>
                {
                    new()
                    {
                        IsInvestorUpdated = true,
                        Dopa = new IdentityVerification { Status = IdentityStatus.Completed },
                        Led = new IdentityVerification { Status = IdentityStatus.Completed },
                        AccreditedInvestorStatus = IdentityStatus.Completed,
                        RiskLevel3 = new RiskLevel3 { Status = IdentityStatus.Completed },
                        ComplyAdvantage = new IdentityVerification { Status = IdentityStatus.Completed },
                        MatiVerification = new MatiVerification { Status = IdentityStatus.Completed },
                        Fatca = new Fatca
                        {
                            IsPermanentResident = false,
                            IsSurrenderedCitizenship = false,
                            IsUsCitizen = false,
                            IsUsTaxPayer = false
                        },
                        Id = Guid.NewGuid().ToString("N"),
                        InvestorId = Guid.NewGuid().ToString("N"),
                    },
                    new()
                    {
                        IsInvestorUpdated = true,
                        Dopa = new IdentityVerification { Status = IdentityStatus.NotRequired },
                        Led = new IdentityVerification { Status = IdentityStatus.Completed },
                        AccreditedInvestorStatus = IdentityStatus.Completed,
                        RiskLevel3 = new RiskLevel3 { Status = IdentityStatus.Completed },
                        ComplyAdvantage = new IdentityVerification { Status = IdentityStatus.Completed },
                        MatiVerification = new MatiVerification { Status = IdentityStatus.Completed },
                        Fatca = new Fatca
                        {
                            IsPermanentResident = false,
                            IsSurrenderedCitizenship = false,
                            IsUsCitizen = false,
                            IsUsTaxPayer = false
                        },
                        Id = Guid.NewGuid().ToString("N"),
                        InvestorId = Guid.NewGuid().ToString("N"),
                    },
                    new()
                    {
                        IsInvestorUpdated = true,
                        Dopa = new IdentityVerification { Status = IdentityStatus.NotStarted },
                        Led = new IdentityVerification { Status = IdentityStatus.Completed },
                        AccreditedInvestorStatus = IdentityStatus.Completed,
                        RiskLevel3 = new RiskLevel3 { Status = IdentityStatus.Completed },
                        ComplyAdvantage = new IdentityVerification { Status = IdentityStatus.Completed },
                        MatiVerification = new MatiVerification { Status = IdentityStatus.Completed },
                        Fatca = new Fatca
                        {
                            IsPermanentResident = false,
                            IsSurrenderedCitizenship = false,
                            IsUsCitizen = false,
                            IsUsTaxPayer = false
                        },
                        Id = Guid.NewGuid().ToString("N"),
                        InvestorId = Guid.NewGuid().ToString("N"),
                    },
                    new()
                    {
                        IsInvestorUpdated = true,
                        Dopa = new IdentityVerification { Status = IdentityStatus.Error },
                        Led = new IdentityVerification { Status = IdentityStatus.Completed },
                        AccreditedInvestorStatus = IdentityStatus.Completed,
                        RiskLevel3 = new RiskLevel3 { Status = IdentityStatus.Completed },
                        ComplyAdvantage = new IdentityVerification { Status = IdentityStatus.Completed },
                        MatiVerification = new MatiVerification { Status = IdentityStatus.Completed },
                        Fatca = new Fatca
                        {
                            IsPermanentResident = false,
                            IsSurrenderedCitizenship = false,
                            IsUsCitizen = false,
                            IsUsTaxPayer = false
                        },
                        Id = Guid.NewGuid().ToString("N"),
                        InvestorId = Guid.NewGuid().ToString("N"),
                    },
                    new()
                    {
                        IsInvestorUpdated = true,
                        Dopa = new IdentityVerification { Status = IdentityStatus.InvalidIdentity },
                        Led = new IdentityVerification { Status = IdentityStatus.Completed },
                        AccreditedInvestorStatus = IdentityStatus.Completed,
                        RiskLevel3 = new RiskLevel3 { Status = IdentityStatus.Completed },
                        ComplyAdvantage = new IdentityVerification { Status = IdentityStatus.Completed },
                        MatiVerification = new MatiVerification { Status = IdentityStatus.Completed },
                        Fatca = new Fatca
                        {
                            IsPermanentResident = false,
                            IsSurrenderedCitizenship = false,
                            IsUsCitizen = false,
                            IsUsTaxPayer = false
                        },
                        Id = Guid.NewGuid().ToString("N"),
                        InvestorId = Guid.NewGuid().ToString("N"),
                    },
                }.AsQueryable);

            // Act
            var result = await _sut.Handle(new GetKycApplicationsQuery() { DopaVerification = "Completed" }, CancellationToken.None);

            // Assert
            result.Applications.Count.Should().Be(1);
        }
    }
}
