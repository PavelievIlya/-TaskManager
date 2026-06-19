using System.Drawing;
using System.Drawing.Imaging;

namespace TaskManager.Services.Export
{
    /// <summary>
    /// Экспортёр отчёта в формат PDF. Страница отрисовывается средствами GDI+
    /// (System.Drawing) в изображение, которое затем вкладывается в PDF
    /// сборщиком <see cref="PdfDocumentBuilder"/>. Благодаря этому кириллица
    /// отображается корректно без подключения сторонних библиотек.
    /// </summary>
    public class PdfReportExporter : IReportExporter
    {
        public string FormatName => "PDF (документ)";
        public string FileExtension => "pdf";
        public string FileDialogFilter => "PDF-документ (*.pdf)|*.pdf";

        // Размер страницы A4 при 96 точках на дюйм.
        private const int PageWidth = 794;
        private const int PageHeight = 1123;
        private const int Margin = 40;

        public void Export(ReportData data, string filePath)
        {
            var lines = BuildLines(data);
            var pages = RenderPages(lines);
            byte[] pdf = PdfDocumentBuilder.Build(pages);
            File.WriteAllBytes(filePath, pdf);
        }

        /// <summary>
        /// Преобразует табличный отчёт в набор текстовых строк
        /// (заголовок, шапка таблицы, строки данных, итоги).
        /// </summary>
        private static List<TextLine> BuildLines(ReportData data)
        {
            var result = new List<TextLine>();
            result.Add(new TextLine(data.Title, LineKind.Title));
            result.Add(new TextLine($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}", LineKind.Normal));
            result.Add(TextLine.Empty);

            int colCount = data.Headers.Count;
            result.Add(new TextLine(JoinCells(data.Headers.ToArray(), colCount), LineKind.Header));

            foreach (var row in data.Rows)
                result.Add(new TextLine(JoinCells(row, colCount), LineKind.Normal));

            if (data.SummaryLines.Count > 0)
            {
                result.Add(TextLine.Empty);
                foreach (var line in data.SummaryLines)
                    result.Add(new TextLine(line, LineKind.Header));
            }
            return result;
        }

        private static string JoinCells(string[] cells, int colCount) => string.Join("    ", cells);

        private static List<PdfDocumentBuilder.PageImage> RenderPages(List<TextLine> lines)
        {
            var pages = new List<PdfDocumentBuilder.PageImage>();

            using var titleFont = new Font("Arial", 15, FontStyle.Bold);
            using var headerFont = new Font("Arial", 10, FontStyle.Bold);
            using var normalFont = new Font("Arial", 10, FontStyle.Regular);

            const int lineHeight = 22;
            int maxY = PageHeight - Margin;

            int index = 0;
            while (index < lines.Count)
            {
                var bmp = new Bitmap(PageWidth, PageHeight);
                using (var g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.White);
                    g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

                    int y = Margin;
                    while (index < lines.Count && y + lineHeight <= maxY)
                    {
                        var line = lines[index];
                        Font font = line.Kind switch
                        {
                            LineKind.Title => titleFont,
                            LineKind.Header => headerFont,
                            _ => normalFont
                        };
                        if (!string.IsNullOrEmpty(line.Text))
                            g.DrawString(line.Text, font, Brushes.Black, Margin, y);
                        y += line.Kind == LineKind.Title ? lineHeight + 8 : lineHeight;
                        index++;
                    }
                }

                using var jpegStream = new MemoryStream();
                bmp.Save(jpegStream, ImageFormat.Jpeg);
                bmp.Dispose();

                pages.Add(new PdfDocumentBuilder.PageImage
                {
                    JpegBytes = jpegStream.ToArray(),
                    Width = PageWidth,
                    Height = PageHeight
                });
            }

            if (pages.Count == 0)
            {
                // Гарантируем хотя бы одну (пустую) страницу.
                var bmp = new Bitmap(PageWidth, PageHeight);
                using (var g = Graphics.FromImage(bmp)) g.Clear(Color.White);
                using var jpegStream = new MemoryStream();
                bmp.Save(jpegStream, ImageFormat.Jpeg);
                bmp.Dispose();
                pages.Add(new PdfDocumentBuilder.PageImage
                {
                    JpegBytes = jpegStream.ToArray(),
                    Width = PageWidth,
                    Height = PageHeight
                });
            }

            return pages;
        }

        private enum LineKind { Title, Header, Normal }

        private readonly struct TextLine
        {
            public string Text { get; }
            public LineKind Kind { get; }
            public TextLine(string text, LineKind kind) { Text = text; Kind = kind; }
            public static TextLine Empty => new TextLine(string.Empty, LineKind.Normal);
        }
    }
}
