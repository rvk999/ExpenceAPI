using ExpenceAPI.Models;

namespace ExpenceAPI.Interface
{
    public interface IExpenseService
    {
        Task<Expense> AddExpense(Expense expense);
        Task<List<Expense>> GetAll();
        Task<decimal> GetDailyTotal(DateTime date);
        Task<decimal> GetMonthlyTotal(int year, int month);
        Task<List<CategorySummary>> GetCategoryWise(int year, int month);
        Task<PagedResult<Expense>> Search(string category, DateTime? from, DateTime? to, int page, int size);
        Task<bool> DeleteExpense(int id);
        Task<Expense?> UpdateExpense(int id, Expense expense);
        Task<byte[]> ExportFilteredPdf(string? category, DateTime? fromDate, DateTime? toDate);
    }
}
