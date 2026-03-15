using OfficeOpenXml;
using System.Data;

namespace QA_Automation.Core.Data
{
    public static class ExcelDataReader
    {
        static ExcelDataReader()
        {
            ExcelPackage.License.SetNonCommercialOrganization("QA_Automation");
        }

        public static DataTable ReadSheet(string relativePath, string sheetName)
        {
            var filePath = Path.Combine(AppContext.BaseDirectory, relativePath);
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Excel file not found: {filePath}");
            }

            using var package = new ExcelPackage(new FileInfo(filePath));
            var sheet = package.Workbook.Worksheets[sheetName];
            if (sheet == null)
            {
                throw new ArgumentException($"Worksheet '{sheetName}' not found in {filePath}");
            }

            var table = new DataTable(sheet.Name);
            var hasHeader = true;

            foreach (var firstRowCell in sheet.Cells[1, 1, 1, sheet.Dimension.End.Column])
            {
                table.Columns.Add(hasHeader ? firstRowCell.Text : $"Column{firstRowCell.Start.Column}");
            }

            var startRow = hasHeader ? 2 : 1;
            for (var rowNum = startRow; rowNum <= sheet.Dimension.End.Row; rowNum++)
            {
                var wsRow = sheet.Cells[rowNum, 1, rowNum, sheet.Dimension.End.Column];
                var row = table.NewRow();
                var colIndex = 0;
                foreach (var cell in wsRow)
                {
                    row[colIndex++] = cell.Text;
                }
                table.Rows.Add(row);
            }

            return table;
        }
    }
}
