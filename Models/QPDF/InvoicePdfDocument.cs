using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SurkshaBillingSystem.Models;
using System;

public class InvoicePdfDocument : IDocument
{
    private readonly Invoice _invoice;

    public InvoicePdfDocument(Invoice invoice)
    {
        _invoice = invoice;
    }

    public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

    public void Compose(IDocumentContainer container)
    {
        var paidAmount = GetPaidAmount();
        var pendingAmount = GetPendingAmount(paidAmount);

        container.Page(page =>
        {
            page.Size(PageSizes.A4);
            page.Margin(30);
            page.DefaultTextStyle(x => x.FontSize(11));

            page.Header().Element(Header);

            page.Content().Column(col =>
            {
                col.Spacing(10);
                col.Item().Element(CustomerInfo);
                col.Item().Element(ItemsTable);

                // Compact totals row
                col.Item().PaddingTop(15).Row(row =>
                {
                    row.RelativeItem().AlignRight().Column(c =>
                    {
                        c.Spacing(3);
                        c.Item().Row(r =>
                        {
                            r.RelativeItem().Text("Total:");
                            r.ConstantItem(100).Text($"₹{_invoice.TotalAmount:N2}").AlignRight();
                        });
                        c.Item().Row(r =>
                        {
                            r.RelativeItem().Text("Paid:");
                            r.ConstantItem(100).Text($"₹{paidAmount:N2}")
                                .AlignRight().FontColor(Colors.Green.Darken1);
                        });
                        c.Item().Row(r =>
                        {
                            r.RelativeItem().Text("Pending:");
                            r.ConstantItem(100).Text($"₹{pendingAmount:N2}")
                                .AlignRight().FontColor(pendingAmount > 0 ? Colors.Red.Darken1 : Colors.Green.Darken1);
                        });
                    });
                });

                col.Item().PaddingTop(15).Element(NotesSection);
            });

            page.Footer().AlignCenter().Element(Footer);
        });
    }

    decimal GetPaidAmount()
    {
        var paidProp = typeof(Invoice).GetProperty("PaidAmount");
        if (paidProp != null)
        {
            var val = paidProp.GetValue(_invoice);
            if (val is decimal dec) return dec;
            if (val is decimal?) return (decimal?)val ?? 0m;
        }
        return 0m;
    }

    decimal GetPendingAmount(decimal paid)
    {
        var pendingProp = typeof(Invoice).GetProperty("PendingAmount");
        if (pendingProp != null)
        {
            var val = pendingProp.GetValue(_invoice);
            if (val is decimal dec) return dec;
            if (val is decimal?) return (decimal?)val ?? Math.Max(0, _invoice.TotalAmount - paid);
        }
        return Math.Max(0, _invoice.TotalAmount - paid);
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
                row.RelativeItem().Text($"Invoice No: {_invoice.InvoiceNo}");
                row.RelativeItem().AlignRight().Text($"Date: {_invoice.InvoiceDate:dd MMM yyyy}");
            });

            col.Item().LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
        });
    }

    void CustomerInfo(IContainer container)
    {
        container.Column(col =>
        {
            col.Spacing(5);
            col.Item().Text($"Customer: {_invoice.CustomerName}").Bold();
            col.Item().Text("Dear Customer, please find below the final invoice for your order.");
        });
    }

    void ItemsTable(IContainer container)
    {
        container.Table(table =>
        {
            table.ColumnsDefinition(columns =>
            {
                columns.RelativeColumn(4);
                columns.RelativeColumn(1);
                columns.RelativeColumn(2);
                columns.RelativeColumn(2);
            });

            table.Header(header =>
            {
                header.Cell().Element(CellStyleHeader).Text("Description").Bold();
                header.Cell().Element(CellStyleHeader).Text("Qty").Bold();
                header.Cell().Element(CellStyleHeader).Text("Rate").Bold();
                header.Cell().Element(CellStyleHeader).Text("Amount").Bold();
            });

            foreach (var item in _invoice.Items)
            {
                table.Cell().Element(CellStyle).Text(item.Description);
                table.Cell().Element(CellStyle).Text(item.Qty.ToString());
                table.Cell().Element(CellStyle).Text($"₹{item.Rate:N2}");
                table.Cell().Element(CellStyle).Text($"₹{item.Amount:N2}");
            }
        });
    }

    static IContainer CellStyle(IContainer container) =>
        container.Border(1).BorderColor(Colors.Grey.Lighten2).Padding(6);

    static IContainer CellStyleHeader(IContainer container) =>
        container.BorderBottom(1).BorderColor(Colors.Grey.Lighten2)
                 .Padding(6).Background(Colors.Grey.Lighten4);

    void NotesSection(IContainer container)
    {
        container.Column(col =>
        {
            col.Spacing(2);
            col.Item().Text("Notes:").Bold();

            var paidAmount = GetPaidAmount();
            var pendingAmount = GetPendingAmount(paidAmount);

            if (pendingAmount > 0)
            {
                col.Item().Text("• Please make payment within 7 days.").Italic();
            }

            col.Item().Text("• Contact support for any queries.").Italic();
        });
    }

    void Footer(IContainer container)
    {
        container.Column(col =>
        {
            col.Spacing(3);
            col.Item().LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
            col.Item().Text("Sales Contact: +91 94845 37684 | Service Contact: +91 85111 11612")
                .FontSize(10).FontColor(Colors.Grey.Darken1).AlignCenter();
            col.Item().Text("Thank you for choosing Suraksha Tech!").FontSize(10).Italic().AlignCenter();
        });
    }
}
