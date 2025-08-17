using System;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Interfaces
{
    public interface ICache
    {
        Task SetRecordAsync<T>(string key, T value, TimeSpan? expiry = null);
        Task<T> GetRecordAsync<T>(string key);
        Task<T> GetRecordAsync<T>(string key, TimeSpan? expiry);
        Task RemoveAsync(string key);
        Task<bool> KeyExistsAsync(string key);
    }
}
