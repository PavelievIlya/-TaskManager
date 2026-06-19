using System.Text;

namespace TaskManager.Services.Export
{
    /// <summary>
    /// Простой сборщик PDF-документа из готовых страниц-изображений (JPEG).
    /// Не зависит от сторонних библиотек: формирует структуру PDF вручную
    /// согласно спецификации (каталог, дерево страниц, объекты-изображения,
    /// таблица перекрёстных ссылок и трейлер).
    ///
    /// Такой подход гарантирует корректное отображение кириллицы: текст
    /// предварительно отрисовывается средствами GDI+ в картинку, а картинка
    /// вкладывается в PDF.
    /// </summary>
    public static class PdfDocumentBuilder
    {
        public class PageImage
        {
            public byte[] JpegBytes { get; set; } = Array.Empty<byte>();
            public int Width { get; set; }
            public int Height { get; set; }
        }

        public static byte[] Build(IList<PageImage> pages)
        {
            using var ms = new MemoryStream();
            var offsets = new List<long>();

            void WriteAscii(string s) => ms.Write(Encoding.ASCII.GetBytes(s));

            // Объекты нумеруются с 1. Заранее планируем структуру:
            //   1 — Catalog, 2 — Pages, затем для каждой страницы по 3 объекта:
            //   Page, Content, Image.
            int objNumber = 0;
            int pagesObjNumber = 2;

            // Заголовок файла.
            WriteAscii("%PDF-1.4\n");
            // Бинарный комментарий — рекомендация спецификации для файлов с бинарными данными.
            ms.Write(new byte[] { (byte)'%', 0xE2, 0xE3, 0xCF, 0xD3, (byte)'\n' });

            // Вспомогательная функция начала объекта.
            void BeginObject(int number)
            {
                while (offsets.Count < number) offsets.Add(0);
                offsets[number - 1] = ms.Position;
                WriteAscii($"{number} 0 obj\n");
            }

            // Резервируем номера объектов для страниц.
            int n = pages.Count;
            var pageObjNums = new int[n];
            var contentObjNums = new int[n];
            var imageObjNums = new int[n];
            objNumber = 2; // 1 и 2 заняты под Catalog и Pages
            for (int i = 0; i < n; i++)
            {
                pageObjNums[i] = ++objNumber;
                contentObjNums[i] = ++objNumber;
                imageObjNums[i] = ++objNumber;
            }
            int totalObjects = objNumber;

            // Объект 1 — Catalog.
            BeginObject(1);
            WriteAscii($"<< /Type /Catalog /Pages {pagesObjNumber} 0 R >>\nendobj\n");

            // Объект 2 — дерево страниц.
            BeginObject(2);
            var kids = new StringBuilder();
            for (int i = 0; i < n; i++) kids.Append($"{pageObjNums[i]} 0 R ");
            WriteAscii($"<< /Type /Pages /Kids [ {kids.ToString().Trim()} ] /Count {n} >>\nendobj\n");

            // Объекты страниц, контента и изображений.
            for (int i = 0; i < n; i++)
            {
                var page = pages[i];

                // Page.
                BeginObject(pageObjNums[i]);
                WriteAscii(
                    $"<< /Type /Page /Parent {pagesObjNumber} 0 R " +
                    $"/MediaBox [0 0 {page.Width} {page.Height}] " +
                    $"/Resources << /XObject << /Im0 {imageObjNums[i]} 0 R >> >> " +
                    $"/Contents {contentObjNums[i]} 0 R >>\nendobj\n");

                // Content stream: рисуем изображение во всю страницу.
                string content = $"q\n{page.Width} 0 0 {page.Height} 0 0 cm\n/Im0 Do\nQ\n";
                byte[] contentBytes = Encoding.ASCII.GetBytes(content);
                BeginObject(contentObjNums[i]);
                WriteAscii($"<< /Length {contentBytes.Length} >>\nstream\n");
                ms.Write(contentBytes);
                WriteAscii("endstream\nendobj\n");

                // Image XObject (JPEG → DCTDecode).
                BeginObject(imageObjNums[i]);
                WriteAscii(
                    $"<< /Type /XObject /Subtype /Image /Width {page.Width} /Height {page.Height} " +
                    $"/ColorSpace /DeviceRGB /BitsPerComponent 8 /Filter /DCTDecode " +
                    $"/Length {page.JpegBytes.Length} >>\nstream\n");
                ms.Write(page.JpegBytes);
                WriteAscii("\nendstream\nendobj\n");
            }

            // Таблица перекрёстных ссылок (xref).
            long xrefPos = ms.Position;
            WriteAscii($"xref\n0 {totalObjects + 1}\n");
            WriteAscii("0000000000 65535 f \n");
            for (int i = 0; i < totalObjects; i++)
                WriteAscii($"{offsets[i]:D10} 00000 n \n");

            // Трейлер.
            WriteAscii($"trailer\n<< /Size {totalObjects + 1} /Root 1 0 R >>\nstartxref\n{xrefPos}\n%%EOF");

            return ms.ToArray();
        }
    }
}
