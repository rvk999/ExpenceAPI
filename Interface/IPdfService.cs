using ExpenceAPI.Models;

namespace ExpenceAPI.Interface
{
    public interface IPdfService
    {
        byte[] GenerateFilteredReport(
    List<Expense> expenses,
    List<CategorySummary> categoryTotals,
    decimal grandTotal);
    }
}
