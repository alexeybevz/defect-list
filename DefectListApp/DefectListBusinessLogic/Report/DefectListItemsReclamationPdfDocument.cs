using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using DefectListDomain.Models;
using DefectListDomain.ReportParameters;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace DefectListBusinessLogic.Report
{
    /// <summary>
    /// QuestPDF layout for the reclamation defect list.
    /// The layout follows the supplied one-page Crystal Reports PDF sample.
    /// </summary>
    public sealed class DefectListItemsReclamationPdfDocument : IDocument
    {
        private readonly DefectListItemsRptParm _parameter;
        private readonly string _fontFamily;
        private readonly IReadOnlyList<BomItem> _items;

        private static readonly string[] Headers =
        {
            "Обозначение детали",
            "Наименование детали",
            "Выявленная\nнеисправность",
            "Мероприятия по изучению\nи устранению\nнеисправности дефекта",
            "Результаты изучения",
            "Решение\nответственного\nисполнителя, срок\nвыполнения\n(подпись, дата)",
            "Отметка о\nвыполнении\nрешения\n(подпись, дата)"
        };

        // Relative widths approximate the proportions in the supplied PDF.
        private static readonly float[] Widths =
        {
            1.18f, 1.12f, 0.90f, 1.15f, 1.00f, 0.88f, 0.72f
        };

        public DefectListItemsReclamationPdfDocument(DefectListItemsRptParm parameter, string fontFamily = "Lato")
        {
            if (parameter == null)
                throw new ArgumentNullException(nameof(parameter));

            _parameter = parameter;
            _items = (parameter.BomItems ?? Enumerable.Empty<BomItem>()).ToList();
            _fontFamily = fontFamily;
        }

        public DocumentMetadata GetMetadata()
        {
            return new DocumentMetadata
            {
                Title = "Ведомость дефектов при восстановлении рекламационного изделия",
                Author = ""
            };
        }

        public DocumentSettings GetSettings()
        {
            return DocumentSettings.Default;
        }

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.MarginLeft(12);
                page.MarginRight(12);
                page.MarginTop(40);
                page.MarginBottom(40);
                page.DefaultTextStyle(x => x.FontFamily(_fontFamily).FontSize(9));

                page.Header()
                    .PaddingBottom(7)
                    .Element(x => ComposeHeader(x));

                page.Content().Column(column =>
                {
                    column.Spacing(8);
                    column.Item().Element(x => ComposeTable(x));
                    column.Item().Element(x => ComposeSignatures(x));
                });
            });
        }

        private void ComposeHeader(IContainer container)
        {
            container.Column(column =>
            {
                column.Item().Row(row =>
                {
                    row.RelativeItem().Text(
                        "ВЕДОМОСТЬ дефектов при восстановлении рекламационного изделия " +
                        Safe(_parameter.Izdel) + " № " + Safe(_parameter.SerialNumber))
                        .SemiBold().FontSize(10);

                    row.ConstantItem(95).AlignRight().Text(text =>
                    {
                        text.DefaultTextStyle(x => x.SemiBold().FontSize(10));
                        text.Span("Страница ");
                        text.CurrentPageNumber();
                        text.Span(" из ");
                        text.TotalPages();
                    });
                });

                column.Item().Text(text =>
                {
                    text.DefaultTextStyle(x => x.SemiBold().FontSize(10));
                    text.Span("согласно договора ");
                    text.Span(Safe(_parameter.Contract));
                    text.Span(" от ");
                    text.Span(FormatDate(_parameter.ContractDateOpen));
                    text.Span(". Дата составления ");
                    text.Span(_parameter.DateOfPreparation.ToString(
                        "dd.MM.yyyy", CultureInfo.GetCultureInfo("ru-RU")));
                });
            });
        }

        private void ComposeTable(IContainer container)
        {
            container.Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    foreach (var width in Widths)
                        columns.RelativeColumn(width);
                });

                table.Header(header =>
                {
                    for (var i = 0; i < Headers.Length; i++)
                    {
                        var index = i;
                        header.Cell()
                            .Element(HeaderCell)
                            .AlignCenter()
                            .AlignMiddle()
                            .Text(Headers[index])
                            .SemiBold()
                            .FontSize(10);
                    }
                });

                foreach (var item in _items)
                {
                    BoldPlusUnderlineCell(table.Cell(), Safe(item.Detal), item);
                    BoldPlusUnderlineCell(table.Cell(), Safe(item.DetalIma), item);
                    table.Cell().Element(BodyCell).Text(Safe(item.Defect));
                    table.Cell().Element(BodyCell).Text(Safe(item.ResearchAction));
                    table.Cell().Element(BodyCell).Text(Safe(item.ResearchResult));
                    table.Cell().Element(BodyCell).Text(Safe(item.FinalDecision));
                    table.Cell().Element(BodyCell).Text(Safe(null));
                }
            });
        }

        private void ComposeSignatures(IContainer container)
        {
            var roles = new[]
            {
                "Ведущий инженер-конструктор ОКБ / ОАН",
                "Представитель ОТК",
                "Представитель сборочно-испытательного цеха"
            };

            container.PaddingLeft(300).PaddingTop(10).Column(column =>
            {
                foreach (var role in roles)
                {
                    column.Item().PaddingVertical(3).Row(row =>
                    {
                        // Название подписанта
                        row.RelativeItem(1.1f).AlignMiddle()
                            .Text(role).FontSize(12);

                        // Короткая линия
                        row.ConstantItem(80).Column(line =>
                        {
                            line.Item().Height(12);
                            line.Item().BorderBottom(0.7f);
                        });

                        // Расстояние между линиями
                        row.ConstantItem(5);

                        // Остаточная линия и Ф.И.О.
                        row.RelativeItem(0.7f).Column(line =>
                        {
                            line.Item().Height(12);
                            line.Item().BorderBottom(0.7f);
                            line.Item().AlignCenter().Text("Ф.И.О.").FontSize(8);
                        });
                    });
                }
            });
        }

        private static IContainer HeaderCell(IContainer container)
        {
            return container
                .Border(0.6f)
                .PaddingHorizontal(2)
                .PaddingVertical(3)
                .MinHeight(34);
        }

        private static IContainer BodyCell(IContainer container)
        {
            return container
                .Border(0.5f)
                .PaddingHorizontal(2)
                .PaddingVertical(2)
                .MinHeight(13);
        }

        private static string Safe(string value)
        {
            return value ?? string.Empty;
        }

        private static string FormatDate(DateTime? value)
        {
            return value.HasValue
                ? value.Value.ToString("dd.MM.yyyy", CultureInfo.GetCultureInfo("ru-RU"))
                : string.Empty;
        }

        private static bool IsAssembly(string detalTyp)
        {
            return detalTyp == "сб.ед" || detalTyp == "издел";
        }

        private static void BoldPlusUnderlineCell(
            IContainer container,
            string value,
            BomItem bomItem)
        {
            var text = container.Element(BodyCell).Text(Safe(value));

            if (IsAssembly(bomItem.DetalTyp))
                text.Bold();

            if (IsAssembly(bomItem.DetalTyp))
                text.Underline();
        }
    }
}
