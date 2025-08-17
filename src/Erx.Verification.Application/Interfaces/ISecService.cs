using System.Threading.Tasks;

namespace Erx.Verification.Application.Interfaces
{
    public interface ISecService
    {
        Task UpdateCustomerDataAsync(string investorId);
        Task UpdateIdentityAsync(string investorId);
    }
}
