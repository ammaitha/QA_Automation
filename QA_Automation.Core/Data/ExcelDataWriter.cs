using OfficeOpenXml;
using System.Data;

namespace QA_Automation.Core.Data
{
    /// <summary>
    /// Writes data to Excel files using EPPlus.
    /// </summary>
    public static class ExcelDataWriter
    {
        static ExcelDataWriter()
        {
            ExcelPackage.License.SetNonCommercialOrganization("QA_Automation");
        }

        /// <summary>
        /// Writes a <see cref="DataTable"/> to the specified sheet in an Excel file.
        /// </summary>
        public static void WriteSheet(string filePath, string sheetName, DataTable data)
        {
            var directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            using var package = new ExcelPackage(new FileInfo(filePath));

            var existing = package.Workbook.Worksheets[sheetName];
            if (existing != null)
            {
                package.Workbook.Worksheets.Delete(existing);
            }

            var sheet = package.Workbook.Worksheets.Add(sheetName);

            // Write headers
            for (var col = 0; col < data.Columns.Count; col++)
            {
                sheet.Cells[1, col + 1].Value = data.Columns[col].ColumnName;
            }

            // Write rows
            for (var row = 0; row < data.Rows.Count; row++)
            {
                for (var col = 0; col < data.Columns.Count; col++)
                {
                    sheet.Cells[row + 2, col + 1].Value = data.Rows[row][col]?.ToString();
                }
            }

            package.Save();
        }
    }
}
