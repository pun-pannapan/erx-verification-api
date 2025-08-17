using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Models.Sec;
using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Erx.Verification.Infrastructure.Services
{
    internal class EncryptionService : IEncryptionService
    {
        private readonly ISecRepository<TokenPassphrase> _passphraseRepository;
        private readonly ICache _cache;

        public EncryptionService(ISecRepository<TokenPassphrase> passphraseRepository, ICache cache)
        {
            _passphraseRepository = passphraseRepository;
            _cache = cache;
        }

        public string Encrypt(string key, string plainText)
        {
            var iv = new byte[16];

            using var aes = Aes.Create();
            aes.Key = Encoding.UTF8.GetBytes(key);
            aes.IV = iv;

            var et = aes.CreateEncryptor(aes.Key, aes.IV);
            using var memoryStream = new MemoryStream();
            using var cryptoStream = new CryptoStream(memoryStream, et, CryptoStreamMode.Write);
            using (var streamWriter = new StreamWriter(cryptoStream))
            {
                streamWriter.Write(plainText);
            }

            var array = memoryStream.ToArray();
            return Convert.ToBase64String(array);
        }

        public string Decrypt(string key, string cipherText)
        {
            var iv = new byte[16];
            var buffer = Convert.FromBase64String(cipherText);
            using var aes = Aes.Create();
            aes.Key = Encoding.UTF8.GetBytes(key);
            aes.IV = iv;
            var dc = aes.CreateDecryptor(aes.Key, aes.IV);

            using var memoryStream = new MemoryStream(buffer);
            using var cryptoStream = new CryptoStream(memoryStream, dc, CryptoStreamMode.Read);
            using var streamReader = new StreamReader(cryptoStream);
            return streamReader.ReadToEnd();
        }

        public async Task<string> GetPassphraseAsync(string token)
        {
            var passphrase = await _cache.GetRecordAsync<TokenPassphrase>(token, TimeSpan.FromHours(1));

            if (passphrase is not null) return passphrase.Passphrase;

            passphrase = (await _passphraseRepository.QueryDefinitionAsync(e => e.Where(f => f.Id == token)))
                .OrderByDescending(e => e.CreatedDateTime)
                .FirstOrDefault();
            await _cache.SetRecordAsync(token, passphrase, TimeSpan.FromHours(1));

            return passphrase?.Passphrase;
        }

        public async Task<string> CreatePassphraseAsync(string token)
        {
            var passphrase = new TokenPassphrase
            {
                Id = token,
                CreatedDateTime = DateTime.UtcNow,
                Passphrase = Guid.NewGuid().ToString("N")
            };

            await _passphraseRepository.CreateEntityAsync(passphrase);
            return passphrase.Passphrase;
        }
    }
}
