using System.Text;
using System.Xml;

namespace TaskManager.Services.Export
{
    /// <summary>
    /// Экспортёр отчёта в формат Excel. Использует открытый формат
    /// SpreadsheetML (Excel 2003 XML), который Microsoft Excel и LibreOffice
    /// открывают без дополнительных библиотек. Кириллица поддерживается
    /// полностью (UTF-8).
    /// </summary>
    public class ExcelReportExporter : IReportExporter
    {
        public string FormatName => "Excel (таблица)";
        public string FileExtension => "xls";
        public string FileDialogFilter => "Книга Excel (*.xls)|*.xls";

        public void Export(ReportData data, string filePath)
        {
            var settings = new XmlWriterSettings
            {
                Indent = true,
                Encoding = new UTF8Encoding(false)
            };

            using var writer = XmlWriter.Create(filePath, settings);
            writer.WriteProcessingInstruction("mso-application", "progid=\"Excel.Sheet\"");
            writer.WriteStartElement("Workbook", "urn:schemas-microsoft-com:office:spreadsheet");
            writer.WriteAttributeString("xmlns", "ss", null, "urn:schemas-microsoft-com:office:spreadsheet");

            // Стиль для заголовка (жирный шрифт).
            writer.WriteStartElement("Styles");
            writer.WriteStartElement("Style");
            writer.WriteAttributeString("ss", "ID", null, "header");
            writer.WriteStartElement("Font");
            writer.WriteAttributeString("ss", "Bold", null, "1");
            writer.WriteEndElement(); // Font
            writer.WriteEndElement(); // Style
            writer.WriteEndElement(); // Styles

            writer.WriteStartElement("Worksheet");
            writer.WriteAttributeString("ss", "Name", null, "Отчёт");
            writer.WriteStartElement("Table");

            // Строка с названием отчёта.
            WriteRow(writer, new[] { data.Title }, "header");

            // Строка заголовков колонок.
            WriteRow(writer, data.Headers.ToArray(), "header");

            // Строки данных.
            foreach (var row in data.Rows)
                WriteRow(writer, row, null);

            // Итоговые строки.
            foreach (var line in data.SummaryLines)
                WriteRow(writer, new[] { line }, "header");

            writer.WriteEndElement(); // Table
            writer.WriteEndElement(); // Worksheet
            writer.WriteEndElement(); // Workbook
        }

        private static void WriteRow(XmlWriter writer, string[] cells, string? styleId)
        {
            writer.WriteStartElement("Row");
            foreach (var cell in cells)
            {
                writer.WriteStartElement("Cell");
                if (styleId != null)
                    writer.WriteAttributeString("ss", "StyleID", null, styleId);
                writer.WriteStartElement("Data");
                writer.WriteAttributeString("ss", "Type", null, "String");
                writer.WriteString(cell ?? string.Empty);
                writer.WriteEndElement(); // Data
                writer.WriteEndElement(); // Cell
            }
            writer.WriteEndElement(); // Row
        }
    }
}
