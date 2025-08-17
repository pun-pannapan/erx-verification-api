using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.Options;
using Erx.Verification.Domain.Exceptions;
using Microsoft.Extensions.Options;
using Okta.Sdk;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Infrastructure.Okta
{
    internal class OktaService : IOktaService
    {
        private readonly IOktaClient _client;
        private readonly OktaOptions _options;
        private readonly ILogger _logger;

        public OktaService(IOktaClient client, IOptions<OktaOptions> options, ILogger logger)
        {
            _client = client;
            _logger = logger;
            _options = options.Value;
        }

        public async Task<bool> ChangeUserPasswordAsync(string oktaId, string oldPassword, string newPassword, CancellationToken token)
        {
            var request = new ChangePasswordRequest
            {
                OldPassword = new PasswordCredential { Value = oldPassword },
                NewPassword = new PasswordCredential { Value = newPassword }
            };
            await _client.Users.ChangePasswordAsync(request, oktaId, token);
            return true;
        }

        public async Task DeleteUserAsync(string oktaId, CancellationToken token)
        {
            try
            {
                // Deactivate user
                await _client.Users.DeactivateOrDeleteUserAsync(oktaId, cancellationToken: token);

                // Delete user
                await _client.Users.DeactivateOrDeleteUserAsync(oktaId, cancellationToken: token);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Delete user error");
            }
        }

        public async Task<List<string>> GetGroupNamesAsync(string oktaId)
        {
            var user = await _client.Users.GetUserAsync(oktaId);
            var groupNames = await user.Groups.Select(e => e.Profile.Name).ToListAsync();
            return groupNames;
        }

        public async Task<bool> IsUserVerifiedAsync(string oktaId)
        {
            if (!_options.IsPhoneDuplicateCheck)
            {
                return true;
            }

            var user = await _client.Users.GetUserAsync(oktaId);
            var isVerified = await user.Groups.AnyAsync(e => e.Profile.Name.ToLowerInvariant() == "verified");
            return isVerified;
        }

        public async Task AddUserToGroupAsync(string oktaId, string groupName)
        {
            var groups = _client.Groups.ListGroups();
            var group = await groups.FirstOrDefaultAsync(e => e.Profile.Name.ToLowerInvariant() == groupName);
            if (group is null) throw new GenericException("Group was not found");

            var user = await _client.Users.GetUserAsync(oktaId);
            await user.AddToGroupAsync(group.Id);
        }

        public async Task<string> GetEnrolledSmsMfaAsync(string oktaId)
        {
            var user = await _client.Users.GetUserAsync(oktaId);
            var factor = (SmsUserFactor)(await user.Factors.FirstOrDefaultAsync(e => e.FactorType == FactorType.Sms));
            return factor != null &&
                   factor.Status == FactorStatus.Active &&
                   !string.IsNullOrWhiteSpace(factor.Profile.PhoneNumber)
                ? factor.Profile.PhoneNumber
                : null;
        }

        public async Task<string> EnrollSmsMfaAsync(string oktaId, string phone)
        {
            try
            {
                var user = await _client.Users.GetUserAsync(oktaId);
                var factor = await user.Factors.FirstOrDefaultAsync(e => e.FactorType == FactorType.Sms);
                if (factor != null)
                {
                    await user.DeleteFactorAsync(factor.Id);
                }

                var response = await user.EnrollFactorAsync(new SmsUserFactor
                {
                    FactorType = FactorType.Sms,
                    Profile = new SmsUserFactorProfile
                    {
                        PhoneNumber = phone
                    }
                }, true);
                return response.Id;
            }
            catch (OktaApiException e)
            {
                throw new GenericException(GetExceptionMessage(e));
            }
        }

        public async Task ResendSmsMfaAsync(string oktaId, string factorId)
        {
            try
            {
                var user = await _client.Users.GetUserAsync(oktaId);
                var factor = await user.GetFactorAsync(factorId);
                var profile = factor.GetProperty<SmsUserFactorProfile>("profile");
                if (profile == null) return;
                var url = $"{_options.OktaDomain}/api/v1/users/{oktaId}/factors/{factorId}/resend";
                await _client.PostAsync(url, new
                {
                    factorType = "sms",
                    provider = "OKTA",
                    profile = new
                    {
                        phoneNumber = profile.PhoneNumber
                    }
                });
            }
            catch (OktaApiException e)
            {
                throw new GenericException(GetExceptionMessage(e));
            }
        }

        public async Task<(bool, string)> VerifySmsAsync(string oktaId, string factorId, string token)
        {
            try
            {
                var user = await _client.Users.GetUserAsync(oktaId);
                var factor = await user.GetFactorAsync(factorId);
                var result = await factor.ActivateAsync(new ActivateFactorRequest
                {
                    PassCode = token
                }, oktaId);
                var profile = factor.GetProperty<SmsUserFactorProfile>("profile");
                return (true, profile?.PhoneNumber);
            }
            catch (OktaApiException e)
            {
                throw new GenericException(GetExceptionMessage(e));
            }
        }

        private static string GetExceptionMessage(OktaApiException e)
        {
            return $"{e.ErrorSummary} {string.Join(", ", e.ErrorCauses.Select(ex => ex.ErrorSummary))}".Trim();
        }
    }
}
