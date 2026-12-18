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
    /// Replaces the CrystalReports-based DefectListItemsRptBuilder.
    /// Returns generated PDF content instead of Crystal ReportClass instances.
    /// </summary>
    public sealed class DefectListItemsPdfRptBuilder : IReportBuilder<PdfReportResult>
    {
        private readonly IParmBuilder<DefectListItemsRptParm> _parmBuilder;

        public DefectListItemsPdfRptBuilder(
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

                Validate(parameter, items);

                // Keep the old behavior: do not create an empty report.
                if (items.Count == 0)
                    continue;

                // Snapshot the collection so validation and rendering use identical data.
                parameter.BomItems = items;

                var createdAt = DateTime.Now;
                var fileName = string.Format(
                    "Дефектовочная ведомость. {0}. {1} от {2:yyyy-MM-dd HH-mm-ss}.pdf",
                    SafeFilePart(parameter.Izdel),
                    SafeFilePart(parameter.SerialNumber),
                    createdAt);

                var document = new DefectListItemsPdfDocument(parameter, "Times New Roman");
                var pdfBytes = document.GeneratePdf();

                reports.Add(new PdfReportResult(fileName, pdfBytes));
            }

            return reports;
        }

        private static void Validate(
            DefectListItemsRptParm parameter,
            IList<BomItem> items)
        {
            if (!parameter.IsUseFinalDecision)
                return;

            var hasEmptyFinalDecision = items.Any(
                x => string.IsNullOrWhiteSpace(x.FinalDecision));

            if (hasEmptyFinalDecision)
            {
                throw new ArgumentException(
                    "Формирование отчета отменено, т.к. в составе присутствуют позиции " +
                    "с незаполненным полем 'Окончательное решение по устранению'.");
            }

            var rowsWithEmptySerialNumber = items
                .Where(x =>
                    x.IsExpensive &&
                    string.IsNullOrWhiteSpace(x.SerialNumber) &&
                    string.Equals(
                        x.FinalDecision == null ? null : x.FinalDecision.Trim(),
                        "заменить",
                        StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (rowsWithEmptySerialNumber.Count > 0)
            {
                var details = string.Join(
                    Environment.NewLine,
                    rowsWithEmptySerialNumber.Select(x => x.Detal));

                throw new ArgumentException(
                    "Формирование отчета отменено, т.к. в составе присутствуют позиции " +
                    "с окончательным решением 'заменить', у которых не заполнено поле " +
                    "'Серийный номер':" + Environment.NewLine + Environment.NewLine +
                    details);
            }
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