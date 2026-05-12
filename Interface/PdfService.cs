using ExpenceAPI.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
namespace ExpenceAPI.Interface
{
    public class PdfService:IPdfService
    {
        public byte[] GenerateFilteredReport(
    List<Expense> expenses,
    List<CategorySummary> categoryTotals,
    decimal grandTotal)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(20);

                    page.Content().PaddingBottom(20).Column(col =>
                    {
                        col.Spacing(10);

                        // ======================
                        // HEADER
                        // ======================
                        col.Item().Text("Expense Report")
                            .FontSize(20).Bold().AlignCenter();

                        col.Item().Text($"Generated: {DateTime.Now:dd-MM-yyyy HH:mm}");

                        col.Item().LineHorizontal(1);

                        // ======================
                        // EXPENSE TABLE
                        // ======================
                        col.Item().Text("Expense Details").Bold();

                        col.Item().Element(container => container.Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(3);
                            });

                            // Header
                            table.Header(header =>
                            {
                                header.Cell().Text("Date").Bold();
                                header.Cell().Text("Category").Bold();
                                header.Cell().Text("Amount").Bold();
                                header.Cell().Text("Description").Bold();
                            });

                            // Data
                            foreach (var e in expenses)
                            {
                                table.Cell().Text(e.ExpenseDate.ToString("dd-MM-yyyy"));
                                table.Cell().Text(e.Category.ToString());
                                table.Cell().Text($"₹ {e.Amount:0.00}");
                                table.Cell().Text(e.Description ?? "-");
                            }
                        }));

                        col.Item().LineHorizontal(1);

                        // ======================
                        // CATEGORY TOTALS
                        // ======================
                        col.Item().Text("Category Summary").Bold();

                        col.Item().Element(container => container.Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(3);
                                columns.RelativeColumn(2);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Text("Category").Bold();
                                header.Cell().Text("Total").Bold();
                            });

                            foreach (var c in categoryTotals)
                            {
                                table.Cell().Text(c.Category.ToString());
                                table.Cell().Text($"₹ {c.Total:0.00}");
                            }
                        }));

                        col.Item().LineHorizontal(1);

                        // ======================
                        // GRAND TOTAL
                        // ======================
                        col.Item().AlignRight()
                            .Text($"Grand Total: ₹ {grandTotal:0.00}")
                            .FontSize(14)
                            .Bold();
                    });

                    // ======================
                    // FOOTER (Optional)
                    // ======================
                    page.Footer()
                        .AlignCenter()
                        .Text(x =>
                        {
                            x.Span("Page ");
                            x.CurrentPageNumber();
                            x.Span(" of ");
                            x.TotalPages();
                        });
                });
            }).GeneratePdf();
        }
        //    public byte[] GenerateFilteredReport(
        //List<Expense> expenses,
        //List<CategorySummary> categoryTotals,
        //decimal grandTotal)
        //    {
        //        return Document.Create(container =>
        //        {
        //            container.Page(page =>
        //            {
        //                page.Margin(20);

        //                page.Content().Column(col =>
        //                {
        //                    col.Item().Text("Expense Report")
        //                        .FontSize(20).Bold().AlignCenter();

        //                    col.Item().Text($"Generated: {DateTime.Now}");
        //                    col.Item().LineHorizontal(1);

        //                    // ======================
        //                    // EXPENSE TABLE
        //                    // ======================
        //                    col.Item().Text("Expense Details").Bold();

        //                    col.Item().Table(table =>
        //                    {
        //                        table.ColumnsDefinition(columns =>
        //                        {
        //                            columns.RelativeColumn(2);
        //                            columns.RelativeColumn(2);
        //                            columns.RelativeColumn(2);
        //                            columns.RelativeColumn(3);
        //                        });

        //                        table.Header(header =>
        //                        {
        //                            header.Cell().Text("Date").Bold();
        //                            header.Cell().Text("Category").Bold();
        //                            header.Cell().Text("Amount").Bold();
        //                            header.Cell().Text("Description").Bold();
        //                        });

        //                        foreach (var e in expenses)
        //                        {
        //                            table.Cell().Text(e.ExpenseDate.ToShortDateString());
        //                            table.Cell().Text(e.Category.ToString());
        //                            table.Cell().Text($"₹ {e.Amount:0.00}");
        //                            table.Cell().Text(e.Description ?? "");
        //                        }
        //                    });

        //                    col.Item().LineHorizontal(1);

        //                    // ======================
        //                    // CATEGORY TOTALS
        //                    // ======================
        //                    col.Item().Text("Category Summary").Bold();

        //                    col.Item().Table(table =>
        //                    {
        //                        table.ColumnsDefinition(columns =>
        //                        {
        //                            columns.RelativeColumn(3);
        //                            columns.RelativeColumn(2);
        //                        });

        //                        table.Header(header =>
        //                        {
        //                            header.Cell().Text("Category").Bold();
        //                            header.Cell().Text("Total").Bold();
        //                        });

        //                        foreach (var c in categoryTotals)
        //                        {
        //                            table.Cell().Text(c.Category.ToString());
        //                            table.Cell().Text($"₹{c.Total:0.00}");
        //                        }
        //                    });

        //                    col.Item().LineHorizontal(1);

        //                    // ======================
        //                    // GRAND TOTAL
        //                    // ======================
        //                    col.Item().AlignRight()
        //                        .Text($"Grand Total: ₹{grandTotal}")
        //                        .FontSize(14)
        //                        .Bold();
        //                });
        //            });
        //        }).GeneratePdf();
        //    }
    }
}
