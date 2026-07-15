using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SurkshaBillingSystem.Models;
using System.Linq;
using System.Collections.Generic;
using System;

public class QuotationPdfDocument : IDocument
{
    private readonly Quotation _quotation;

    public QuotationPdfDocument(Quotation quotation)
    {
        _quotation = quotation;
    }

    public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

    public void Compose(IDocumentContainer container)
    {
        var items = _quotation.Items ?? new List<QuotationItem>();

        // compute amounts safely (fall back if TaxAmount/TaxPercent not set)
        decimal subtotal = items.Sum(i => i.Amount);
        decimal totalTax = items.Sum(i =>
        {
            if (i.TaxAmount > 0) return i.TaxAmount;
            var pct = (i.TaxPercent <= 0) ? 18m : i.TaxPercent;
            return Math.Round(i.Amount * (pct / 100m), 2);
        });
        decimal grandTotal = subtotal + totalTax;

        container.Page(page =>
        {
            page.Size(PageSizes.A4);
            page.Margin(30);
            // reduced font size ~ 2-3% for denser table
            page.DefaultTextStyle(x => x.FontSize(10.5f));

            page.Header().Element(Header); // fixed header for premium look

            page.Content().Column(col =>
            {
                col.Spacing(10);
                col.Item().Element(QuotationInfo);
                col.Item().Element(ItemsTable);

                // Totals block
                col.Item().PaddingTop(10).AlignRight().Column(tot =>
                {
                    tot.Item().Text($"Subtotal: ₹{subtotal:N2}").FontSize(10f);
                    tot.Item().Text($"Total Tax: ₹{totalTax:N2}").FontSize(10f);
                    tot.Item().Text($"Grand Total: ₹{grandTotal:N2}").FontSize(13f).Bold();
                });

                col.Item().PaddingTop(15).Element(NotesSection);
            });

            page.Footer().AlignCenter().Element(Footer);
        });
    }

    void Header(IContainer container)
    {
        container.Column(col =>
        {
            col.Spacing(5);
            col.Item().Text("Suraksha Tech").FontSize(24).Bold().FontColor(Colors.Blue.Darken1);
            col.Item().Text("“Innovating Technology, Securing Solutions”")
                    .FontSize(12).Italic().FontColor(Colors.Grey.Darken1);

            col.Item().Row(row =>
            {
                row.RelativeItem().Text($"Quotation No: {_quotation.QuotationNo}");
                row.RelativeItem().AlignRight().Text($"Date: {_quotation.QuotationDate:dd MMM yyyy}");
            });

            col.Item().LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
        });
    }

    void QuotationInfo(IContainer container)
    {
        container.Column(col =>
        {
            col.Spacing(5);
            col.Item().Text($"Customer Name: {_quotation.CustomerName}").Bold();
            col.Item().Text("Dear Customer, please find below our quotation for your reference.");
        });
    }

    void ItemsTable(IContainer container)
    {
        var items = _quotation.Items ?? new List<QuotationItem>();

        container.Table(table =>
        {
            // Use constant column widths to ensure numeric/tax columns don't wrap.
            // A4 usable width after margins ~ 535 points. Columns chosen to fit that width.
            table.ColumnsDefinition(columns =>
            {
                columns.ConstantColumn(240); // Description
                columns.ConstantColumn(40);  // Qty
                columns.ConstantColumn(70);  // Rate
                columns.ConstantColumn(50);  // Tax %
                columns.ConstantColumn(70);  // Tax Amt
                columns.ConstantColumn(65);  // Amount (Incl Tax)
            });

            table.Header(header =>
            {
                // Slightly smaller header font to fit
                header.Cell().Element(CellStyleHeader).Text("Description").FontSize(10).Bold();
                header.Cell().Element(CellStyleHeader).Text("Qty").FontSize(10).Bold().AlignCenter();
                header.Cell().Element(CellStyleHeader).Text("Rate").FontSize(10).Bold().AlignRight();
                header.Cell().Element(CellStyleHeader).Text("Tax %").FontSize(10).Bold().AlignRight();
                header.Cell().Element(CellStyleHeader).Text("Tax Amt").FontSize(10).Bold().AlignRight();
                header.Cell().Element(CellStyleHeader).Text("Amount (Incl. Tax)").FontSize(10).Bold().AlignRight();
            });

            foreach (var item in items)
            {
                var baseAmount = item.Amount;
                var taxPercent = (item.TaxPercent <= 0) ? 18m : item.TaxPercent;
                var taxAmount = (item.TaxAmount > 0) ? item.TaxAmount : Math.Round(baseAmount * (taxPercent / 100m), 2);
                var rowTotal = baseAmount + taxAmount;

                table.Cell().Element(CellStyle).Text(item.Description).FontSize(9.5f);
                table.Cell().Element(CellStyle).AlignCenter().Text(item.Qty.ToString()).FontSize(9.5f);
                table.Cell().Element(CellStyle).AlignRight().Text($"₹{baseAmount:N2}").FontSize(9.5f);
                table.Cell().Element(CellStyle).AlignRight().Text($"{taxPercent:N2}%").FontSize(9.5f);
                table.Cell().Element(CellStyle).AlignRight().Text($"₹{taxAmount:N2}").FontSize(9.5f);
                table.Cell().Element(CellStyle).AlignRight().Text($"₹{rowTotal:N2}").FontSize(9.5f);
            }
        });
    }

    static IContainer CellStyle(IContainer container)
    {
        return container.Border(1).BorderColor(Colors.Grey.Lighten2).Padding(6);
    }

    static IContainer CellStyleHeader(IContainer container)
    {
        return container.BorderBottom(1).BorderColor(Colors.Grey.Lighten2)
                        .Padding(6).Background(Colors.Grey.Lighten4);
    }

    void NotesSection(IContainer container)
    {
        container.Column(col =>
        {
            col.Spacing(2);
            col.Item().Text("Notes:").Bold();
            col.Item().Text("• This is a quotation and does not constitute a final invoice.").Italic();
            col.Item().Text("• Quotation is valid for 7 days from the date issued.").Italic();
            col.Item().Text("• Prices mentioned are indicative and may vary depending on final confirmation.").Italic();
            col.Item().Text("• Delivery, taxes, and additional charges are included in the 'Amount (Incl. Tax)' column.").Italic();
            col.Item().Text("• Terms and conditions apply as per company policy.").Italic();
        });
    }

    void Footer(IContainer container)
    {
        container.Column(col =>
        {
            col.Spacing(3);
            col.Item().LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
            col.Item().Text("Sales Contact: +91 94845 37684 | Service Contact: +91 90333 42003")
                .FontSize(10).FontColor(Colors.Grey.Darken1).AlignCenter();
            col.Item().Text("Thank you for considering Suraksha Tech!").FontSize(10).Italic().AlignCenter();
        });
    }
}
