using DefectListDomain.Models;
using DefectListDomain.ReportParameters;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace DefectListBusinessLogic.Report
{
    /// <summary>
    /// QuestPDF replacement for the visual part of DefectListItems.rpt.
    /// The layout is based on the supplied PDF sample; exact matching should be
    /// finalized by comparing rendered output with the original Crystal Reports PDF.
    /// </summary>
    public sealed class DefectListItemsPdfDocument : IDocument
    {
        private readonly DefectListItemsRptParm _parameter;
        private readonly IReadOnlyList<BomItem> _items;
        private readonly string _fontFamily;

        private static readonly string[] ColumnHeaders =
        {
            "Код детали",
            "Наименование детали",
            "Зав. №\nдет",
            "Тип",
            "Кол-во",
            "ЕИ",
            "Установленный\nдефект",
            "Решение по\nустранению",
            "Применяе-\nмый тех.\nпроцесс",
            "Приме-\nчание",
            "Отметка о\nвыполнении\nработ (по сб.ед.)"
        };

        // Relative widths tuned to the proportions in the supplied one-page PDF.
        private static readonly float[] ColumnWidths =
        {
            1.65f, 1.61f, 0.48f, 0.40f, 0.50f, 0.35f,
            1.35f, 1.12f, 0.82f, 0.65f, 1.02f
        };

        public DefectListItemsPdfDocument(DefectListItemsRptParm parameter, string fontFamily = "Lato")
        {
            if (parameter == null) throw new ArgumentNullException(nameof(parameter));

            _parameter = parameter;
            _items = (parameter.BomItems ?? Enumerable.Empty<BomItem>()).ToList();
            _fontFamily = string.IsNullOrWhiteSpace(fontFamily) ? "Lato" : fontFamily;
        }

        public DocumentMetadata GetMetadata()
        {
            return new DocumentMetadata
            {
                Title = "Дефектовочная ведомость",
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
                        (_parameter.IsUseFinalDecision ? "Дефектовочная ведомость на ремонт " : "Первичная дефектовочная ведомость на ремонт ") +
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
                    text.Span(_parameter.DateOfPreparation.ToString("dd.MM.yyyy", CultureInfo.GetCultureInfo("ru-RU")));
                });
            });
        }

        private void ComposeTable(IContainer container)
        {
            container.Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    foreach (var width in ColumnWidths)
                        columns.RelativeColumn(width);
                });

                table.Header(header =>
                {
                    for (var i = 0; i < ColumnHeaders.Length; i++)
                    {
                        var index = i;
                        var title = index == 7
                            ? (_parameter.IsUseFinalDecision
                                ? "Окончательное\nрешение по\nустранению"
                                : "Первоначальное\nрешение по\nустранению")
                            : ColumnHeaders[index];

                        header.Cell().Element(HeaderCell).AlignCenter().AlignMiddle()
                            .Text(title).SemiBold().FontSize(10);
                    }
                });

                foreach (var item in _items)
                {
                    BoldPlusUnderlinePlusSize14Cell(table.Cell(), Safe(item.Detal), item);
                    BoldPlusUnderlinePlusSize14Cell(table.Cell(), Safe(item.DetalIma), item);
                    table.Cell().Element(BodyCell).AlignCenter().Text(Safe(item.SerialNumber));
                    table.Cell().Element(BodyCell).AlignCenter().Text(Safe(item.DetalTyp));
                    table.Cell().Element(BodyCell).AlignCenter().Text(FormatQuantity(item.QtyMnf));
                    table.Cell().Element(BodyCell).AlignCenter().Text(Safe(item.DetalUm));
                    table.Cell().Element(BodyCell).Text(Safe(item.Defect));
                    table.Cell().Element(BodyCell).Text(Safe(_parameter.IsUseFinalDecision ? item.FinalDecision : item.Decision));
                    table.Cell().Element(BodyCell).Text(Safe(item.TechnologicalProcessUsed));
                    table.Cell().Element(BodyCell).Text(Safe(item.CommentDef));
                    table.Cell().Element(BodyCell).Text(Safe(null));
                }
            });
        }

        private void ComposeSignatures(IContainer container)
        {
            var roles = new[]
            {
                "ЗГД по производству",
                "Представитель ОГК",
                "Представитель отдела 67",
                "Представитель цеха 87",
                "Представитель ОТК",
                "Представитель ОГТ",
                "Представитель 751 ВП МО РФ"
            };

            container.PaddingLeft(370).PaddingTop(10).Column(column =>
            {
                foreach (var role in roles)
                {
                    column.Item().PaddingVertical(3).Row(row =>
                    {
                        // Название подписанта
                        row.RelativeItem(0.5f).AlignMiddle()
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
                        row.RelativeItem(0.5f).Column(line =>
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

        private static string FormatQuantity(float value)
        {
            return value.ToString("0.##", CultureInfo.GetCultureInfo("ru-RU"));
        }

        private static void BoldPlusUnderlinePlusSize14Cell(
            IContainer container,
            string value,
            BomItem bomItem)
        {
            var text = container.Element(BodyCell).Text(Safe(value));

            if (IsAssembly(bomItem.DetalTyp) ||
                IsSpecialPurchaseItem(bomItem.Detal, bomItem.DetalIma))
                text.Bold();

            if (IsAssembly(bomItem.DetalTyp))
                text.Underline();

            if (IsSpecialAssembly(bomItem.DetalIma) ||
                IsSpecialPurchaseItem(bomItem.Detal, bomItem.DetalIma))
                text.FontSize(14);
        }

        private static bool IsAssembly(string detalTyp)
        {
            return detalTyp == "сб.ед" || detalTyp == "издел";
        }

        private static bool IsSpecialAssembly(string detalIma)
        {
            if (detalIma == null)
                return false;

            return
                detalIma.IndexOf("ОПОРА РОТОРА", StringComparison.OrdinalIgnoreCase) >= 0 ||
                detalIma.IndexOf("РОТОР ТУРБОКОМПРЕССОРА", StringComparison.OrdinalIgnoreCase) >= 0 ||
                detalIma.IndexOf("КРЫЛЬЧАТКА", StringComparison.OrdinalIgnoreCase) >= 0 ||
                detalIma.IndexOf("ПУЛЬТ УПРАВЛЕНИЯ", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static bool IsSpecialPurchaseItem(string detal, string detalIma)
        {
            if (detal == null || detalIma == null)
                return false;

            return
                detalIma.IndexOf("АГРЕГАТ ЗАЖИГАНИЯ", StringComparison.OrdinalIgnoreCase) >= 0 ||
                detalIma.IndexOf("СЧЕТЧИК МОТОЧАСОВ", StringComparison.OrdinalIgnoreCase) >= 0 ||
                detalIma.IndexOf("СВЕЧА ЗАЖИГАНИЯ", StringComparison.OrdinalIgnoreCase) >= 0 ||
                detalIma.IndexOf("АГРЕГАТ ТОПЛИВОМАСЛЯНЫЙ", StringComparison.OrdinalIgnoreCase) >= 0 ||
                detalIma.IndexOf("ТЕРМОПАРА Т-82К С ПРОВОДАМИ", StringComparison.OrdinalIgnoreCase) >= 0 ||
                
                string.Equals(detal, "БЗР-2 БЗР2.000ТУ", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(detal, "БЗР-5 БЗР5.000ТУ", StringComparison.OrdinalIgnoreCase) ||
                
                detal.IndexOf("ТМА", StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
