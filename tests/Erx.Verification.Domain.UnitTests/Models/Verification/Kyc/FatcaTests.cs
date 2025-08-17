using Erx.Verification.Domain.Models.Verification.Kyc;
using FluentAssertions;
using NUnit.Framework;

namespace Erx.Verification.Domain.UnitTests.Models.Verification.Kyc
{
    internal class FatcaTests
    {
        [Test]
        public void FatcaVerification_NonUsCitizen_True()
        {
            // Arrange
            var fatca = new Fatca
            {
                IsUsCitizen = false,
                IsPermanentResident = false,
                IsUsTaxPayer = false,
                IsSurrenderedCitizenship = false,

                IsW9Verified = false,
                IsW8Verified = false,
                IsSurrenderCitizenshipVerified = false
            };

            // Act

            // Assert
            fatca.IsVerified.Should().BeTrue();
        }

        [Test]
        public void FatcaVerification_NonUsCitizenWithW8Verified_False()
        {
            // Arrange
            var fatca = new Fatca
            {
                IsUsCitizen = false,
                IsPermanentResident = false,
                IsUsTaxPayer = false,
                IsSurrenderedCitizenship = false,
                IsW9Verified = false,
                IsW8Verified = true,
                IsSurrenderCitizenshipVerified = false
            };

            // Act

            // Assert
            fatca.IsVerified.Should().BeFalse();
        }

        [Test]
        public void FatcaVerification_NonUsCitizenWithW9Verified_False()
        {
            // Arrange
            var fatca = new Fatca
            {
                IsUsCitizen = false,
                IsPermanentResident = false,
                IsUsTaxPayer = false,
                IsSurrenderedCitizenship = false,
                IsW9Verified = true,
                IsW8Verified = false,
                IsSurrenderCitizenshipVerified = false
            };

            // Act

            // Assert
            fatca.IsVerified.Should().BeFalse();
        }

        [Test]
        public void FatcaVerification_NonUsCitizenWithSurrenderCitizenshipVerified_False()
        {
            // Arrange
            var fatca = new Fatca
            {
                IsUsCitizen = false,
                IsPermanentResident = false,
                IsUsTaxPayer = false,
                IsSurrenderedCitizenship = false,
                IsW9Verified = false,
                IsW8Verified = false,
                IsSurrenderCitizenshipVerified = true
            };

            // Act

            // Assert
            fatca.IsVerified.Should().BeFalse();
        }

        [Test]
        public void FatcaVerification_NonUsCitizenWithAllVerified_False()
        {
            // Arrange
            var fatca = new Fatca
            {
                IsUsCitizen = false,
                IsPermanentResident = false,
                IsUsTaxPayer = false,
                IsSurrenderedCitizenship = false,
                IsW9Verified = true,
                IsW8Verified = true,
                IsSurrenderCitizenshipVerified = true
            };

            // Act

            // Assert
            fatca.IsVerified.Should().BeFalse();
        }

        [Test]
        public void FatcaVerification_IsUsCitizenNotVerified_False()
        {
            // Arrange
            var fatca = new Fatca
            {
                IsUsCitizen = true,
                IsPermanentResident = false,
                IsUsTaxPayer = false,
                IsSurrenderedCitizenship = false,

                IsW9Verified = false,
                IsW8Verified = false,
                IsSurrenderCitizenshipVerified = false
            };

            // Act

            // Assert
            fatca.IsVerified.Should().BeFalse();
        }

        [Test]
        public void FatcaVerification_IsUsCitizenVerified_True()
        {
            // Arrange
            var fatca = new Fatca
            {
                IsUsCitizen = true,
                IsPermanentResident = false,
                IsUsTaxPayer = false,
                IsSurrenderedCitizenship = false,

                IsW9Verified = true,
                IsW8Verified = false,
                IsSurrenderCitizenshipVerified = false
            };

            // Act

            // Assert
            fatca.IsVerified.Should().BeTrue();
        }

        [Test]
        public void FatcaVerification_IsUsCitizenVerifiedWithOtherVerification_False()
        {
            // Arrange
            var fatca = new Fatca
            {
                IsUsCitizen = true,
                IsPermanentResident = false,
                IsUsTaxPayer = false,
                IsSurrenderedCitizenship = false,

                IsW9Verified = true,
                IsW8Verified = true,
                IsSurrenderCitizenshipVerified = true
            };

            // Act

            // Assert
            fatca.IsVerified.Should().BeFalse();
        }

        [Test]
        public void FatcaVerification_IsPermanentResidentNotVerified_False()
        {
            // Arrange
            var fatca = new Fatca
            {
                IsUsCitizen = false,
                IsPermanentResident = true,
                IsUsTaxPayer = false,
                IsSurrenderedCitizenship = false,

                IsW9Verified = false,
                IsW8Verified = false,
                IsSurrenderCitizenshipVerified = false
            };

            // Act

            // Assert
            fatca.IsVerified.Should().BeFalse();
        }

        [Test]
        public void FatcaVerification_IsPermanentResidentVerified_True()
        {
            // Arrange
            var fatca = new Fatca
            {
                IsUsCitizen = false,
                IsPermanentResident = true,
                IsUsTaxPayer = false,
                IsSurrenderedCitizenship = false,

                IsW9Verified = true,
                IsW8Verified = false,
                IsSurrenderCitizenshipVerified = false
            };

            // Act

            // Assert
            fatca.IsVerified.Should().BeTrue();
        }

        [Test]
        public void FatcaVerification_IsPermanentResidentWithOtherVerification_False()
        {
            // Arrange
            var fatca = new Fatca
            {
                IsUsCitizen = false,
                IsPermanentResident = true,
                IsUsTaxPayer = false,
                IsSurrenderedCitizenship = false,

                IsW9Verified = true,
                IsW8Verified = true,
                IsSurrenderCitizenshipVerified = true
            };

            // Act

            // Assert
            fatca.IsVerified.Should().BeFalse();
        }

        [Test]
        public void FatcaVerification_IsUsTaxPayerNotVerified_False()
        {
            // Arrange
            var fatca = new Fatca
            {
                IsUsCitizen = false,
                IsPermanentResident = false,
                IsUsTaxPayer = true,
                IsSurrenderedCitizenship = false,

                IsW9Verified = false,
                IsW8Verified = false,
                IsSurrenderCitizenshipVerified = false
            };

            // Act

            // Assert
            fatca.IsVerified.Should().BeFalse();
        }

        [Test]
        public void FatcaVerification_IsUsTaxPayerVerified_True()
        {
            // Arrange
            var fatca = new Fatca
            {
                IsUsCitizen = false,
                IsPermanentResident = false,
                IsUsTaxPayer = true,
                IsSurrenderedCitizenship = false,

                IsW9Verified = true,
                IsW8Verified = false,
                IsSurrenderCitizenshipVerified = false
            };

            // Act

            // Assert
            fatca.IsVerified.Should().BeTrue();
        }

        [Test]
        public void FatcaVerification_IsUsTaxPayerWithOtherVerification_False()
        {
            // Arrange
            var fatca = new Fatca
            {
                IsUsCitizen = false,
                IsPermanentResident = false,
                IsUsTaxPayer = true,
                IsSurrenderedCitizenship = false,

                IsW9Verified = true,
                IsW8Verified = true,
                IsSurrenderCitizenshipVerified = true
            };

            // Act

            // Assert
            fatca.IsVerified.Should().BeFalse();
        }

        [Test]
        public void FatcaVerification_IsSurrenderedCitizenshipNotVerified_False()
        {
            // Arrange
            var fatca = new Fatca
            {
                IsUsCitizen = false,
                IsPermanentResident = false,
                IsUsTaxPayer = false,
                IsSurrenderedCitizenship = true,

                IsW9Verified = false,
                IsW8Verified = false,
                IsSurrenderCitizenshipVerified = false
            };

            // Act

            // Assert
            fatca.IsVerified.Should().BeFalse();
        }

        [Test]
        public void FatcaVerification_IsSurrenderedCitizenshipVerified_True()
        {
            // Arrange
            var fatca = new Fatca
            {
                IsUsCitizen = false,
                IsPermanentResident = false,
                IsUsTaxPayer = false,
                IsSurrenderedCitizenship = true,

                IsW9Verified = false,
                IsW8Verified = true,
                IsSurrenderCitizenshipVerified = true
            };

            // Act

            // Assert
            fatca.IsVerified.Should().BeTrue();
        }

        [Test]
        public void FatcaVerification_IsSurrenderedCitizenshipVerification_False()
        {
            // Arrange
            var fatca = new Fatca
            {
                IsUsCitizen = false,
                IsPermanentResident = false,
                IsUsTaxPayer = false,
                IsSurrenderedCitizenship = true,

                IsW9Verified = true,
                IsW8Verified = true,
                IsSurrenderCitizenshipVerified = true
            };

            // Act

            // Assert
            fatca.IsVerified.Should().BeFalse();
        }
    }
}
