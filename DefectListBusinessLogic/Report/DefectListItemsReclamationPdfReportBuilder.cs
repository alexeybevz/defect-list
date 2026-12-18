using DefectListDomain.Models;
using DefectListDomain.ReportParameters;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ReporterShared.Services.CreateReportService;

namespace DefectListBusinessLogic.Report
{
    /// <summary>
    /// Creates PDF files for the reclamation defect list.
    /// </summary>
    public sealed class DefectListItemsReclamationPdfReportBuilder
        : IReportBuilder<PdfReportResult>
    {
        private readonly IParmBuilder<DefectListItemsRptParm> _parmBuilder;

        public DefectListItemsReclamationPdfReportBuilder(
            IParmBuilder<DefectListItemsRptParm> parmBuilder)
        {
            if (parmBuilder == null)
                throw new ArgumentNullException(nameof(parmBuilder));

            _parmBuilder = parmBuilder;
        }

        public List<PdfReportResult> Create()
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var parameters = _parmBuilder.Create();
            var reports = new List<PdfReportResult>();

            foreach (var parameter in parameters)
            {
                var items = (parameter.BomItems ?? Enumerable.Empty<BomItem>()).ToList();

                if (items.Count == 0)
                    continue;

                parameter.BomItems = items;

                var createdAt = DateTime.Now;
                var fileName = string.Format(
                    "Ведомость. Рекламация на {0}. {1} от {2:yyyy-MM-dd HH-mm-ss}.pdf",
                    SafeFilePart(parameter.Izdel),
                    SafeFilePart(parameter.SerialNumber),
                    createdAt);

                var pdf = new DefectListItemsReclamationPdfDocument(parameter, "Times New Roman")
                    .GeneratePdf();

                reports.Add(new PdfReportResult(fileName, pdf));
            }

            return reports;
        }

        private static string SafeFilePart(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return string.Empty;

            var invalidChars = Path.GetInvalidFileNameChars();
            return new string(value.Where(x => !invalidChars.Contains(x)).ToArray()).Trim();
        }
    }
}