using System.Collections.Generic;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Interfaces
{
    public interface IExcelService
    {
        Task<byte[]> ExportExcelWithAttribute<T>(IList<T> items) where T : IExcelExport;
    }
}
