using ClosedXML.Excel;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Attributes;
using Erx.Verification.Domain.Exceptions;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace Erx.Verification.Infrastructure.Services
{
    internal class ExcelService : IExcelService
    {
        public async Task<byte[]> ExportExcelWithAttribute<T>(IList<T> items) where T : IExcelExport
        {
            using var workbook = new XLWorkbook();

            using var ms = new MemoryStream();

            var tableDt = ToDataTableWithAttribute<T>(items);
            var tableName = items.GetType().Name;
            var worksheet = workbook.Worksheets.Add(tableDt, tableName);
            var colLength = worksheet.Columns().Count();
            for (var i = 1; i <= colLength; i++)
            {
                if (worksheet.Cell(1, i).Value.ToString() != null && worksheet.Cell(1, 1).Value.ToString()?.Length > 0)
                {
                    worksheet.Column(i).AdjustToContents();
                }
                else
                {
                    break;
                }
            }

            await ms.FlushAsync();
            workbook.SaveAs(ms);
            ms.Close();

            return await Task.FromResult(ms.ToArray());
        }

        private DataTable ToDataTableWithAttribute<T>(IList<T> items) where T : IExcelExport
        {
            var excelAttribute = typeof(ExcelExportAttribute).GetCustomAttributes(typeof(ExcelExportAttribute), true).FirstOrDefault() as ExcelExportAttribute;
            var dataTable = new DataTable(excelAttribute?.TableName ?? typeof(T).Name);
            var props = typeof(T).GetProperties()
                .Where(e => e.GetCustomAttribute<ExcelExportColumnAttribute>() is not null)
                .ToArray();

            var ordinalProps = props.Where(e => e.GetCustomAttribute<ExcelExportColumnAttribute>()!.Ordinal > 0)
                .OrderBy(e => e.GetCustomAttribute<ExcelExportColumnAttribute>()!.Ordinal).ToList();
            var nonOrdinalProps =
                props.Where(e => e.GetCustomAttribute<ExcelExportColumnAttribute>()!.Ordinal == 0).ToList();

            var newOrdinal = ordinalProps.Union(nonOrdinalProps).ToArray();

            foreach (var prop in newOrdinal)
            {
                var columnName = prop.PropertyType.GetCustomAttribute<ExcelExportColumnAttribute>()?.ColumnName;
                dataTable.Columns.Add(columnName ?? prop.Name);
            }

            if (dataTable.Columns.Count <= 0)
            {
                throw new ExcelExportException();
            }

            foreach (T item in items)
            {
                var values = new object[newOrdinal.Length];
                for (var i = 0; i < newOrdinal.Length; i++)
                {
                    values[i] = ordinalProps[i].GetValue(item, null);
                }
                dataTable.Rows.Add(values);
            }

            return dataTable;
        }
    }
}
