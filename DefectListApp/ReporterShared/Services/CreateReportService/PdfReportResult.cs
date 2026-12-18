namespace ReporterShared.Services.CreateReportService
{
    public sealed class PdfReportResult
    {
        public PdfReportResult(string fileName, byte[] content)
        {
            FileName = fileName;
            Content = content;
        }

        public string FileName { get; private set; }
        public byte[] Content { get; private set; }
    }
}
