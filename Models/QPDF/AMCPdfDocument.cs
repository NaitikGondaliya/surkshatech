using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SurkshaBillingSystem.Models;

public class AMCPdfDocument : IDocument
{
    private readonly AMC _amc;

    public AMCPdfDocument(AMC amc)
    {
        _amc = amc;
    }

    public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

    public void Compose(IDocumentContainer container)
    {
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
                col.Item().PaddingTop(10).AlignRight()
                    .Text($"Total: ₹{_amc.TotalAmount:F2}")
                    .FontSize(14).Bold();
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
                row.RelativeItem().Text($"AMC No: {_amc.AMCNo}");
                row.RelativeItem().AlignRight().Text($"Date: {_amc.AMCDate:dd MMM yyyy}");
            });

            col.Item().LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
        });
    }

    void CustomerInfo(IContainer container)
    {
        container.Column(col =>
        {
            col.Spacing(5);
            col.Item().Text($"Customer: {_amc.CustomerName}").Bold();
            col.Item().Text($"AMC Period: {_amc.StartDate:dd MMM yyyy} to {_amc.EndDate:dd MMM yyyy}");
            col.Item().Text($"Visit Frequency: {_amc.VisitFrequency}");
            col.Item().Text($"Support Response: {_amc.SupportResponse}");
            col.Item().Text($"Dear Customer, please find below the AMC details for your reference.");
            col.Item().Text($"Status: {_amc.Status}");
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

            foreach (var item in _amc.Items)
            {
                table.Cell().Element(CellStyle).Text(item.Description);
                table.Cell().Element(CellStyle).Text(item.Qty.ToString());
                table.Cell().Element(CellStyle).Text($"₹{item.Rate:F2}");
                table.Cell().Element(CellStyle).Text($"₹{item.Amount:F2}");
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
            col.Item().Text("• This AMC is valid for the period mentioned above.").Italic();
            col.Item().Text("• Services will be provided as per the agreed terms.").Italic();
            col.Item().Text("• Prices may vary for additional requirements.").Italic();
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
