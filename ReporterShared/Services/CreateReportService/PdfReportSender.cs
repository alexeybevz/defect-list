using System;
using System.IO;

namespace ReporterShared.Services.CreateReportService
{
    public class PdfReportSender : IReportSender<PdfReportResult>
    {
        private readonly string _pathToExportDirectory;

        public PdfReportSender(string pathToExportDirectory)
        {
            _pathToExportDirectory = pathToExportDirectory;

            if (!Directory.Exists(pathToExportDirectory))
                throw new DirectoryNotFoundException(
                    "Указанная директория не найдена");
        }

        public void Send(PdfReportResult report)
        {
            if (report == null)
                throw new ArgumentNullException(nameof(report));

            var filePath = Path.Combine(
                _pathToExportDirectory,
                report.FileName);

            File.WriteAllBytes(filePath, report.Content);
        }
    }
}