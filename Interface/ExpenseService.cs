using ExpenceAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ExpenceAPI.Interface
{
    public class ExpenseService : IExpenseService
    {
        private readonly AppDbContext _context;
        private readonly IPdfService _pdfService;
        public ExpenseService(AppDbContext context, IPdfService pdfService)
        {
            _context = context;
            _pdfService = pdfService;
        }

        public async Task<Expense> AddExpense(Expense expense)
        {
            _context.Expenses.Add(expense);
            await _context.SaveChangesAsync();
            return expense;
        }
        public async Task<List<Expense>> GetAll()
        {
            return await _context.Expenses.ToListAsync();
        }

        public async Task<decimal> GetDailyTotal(DateTime date)
        {
            return await _context.Expenses
           .Where(x => x.ExpenseDate.Date == date.Date)
           .SumAsync(x => x.Amount);
        }
        public async Task<decimal> GetMonthlyTotal(int year, int month)
        {
            return await _context.Expenses
           .Where(x => x.ExpenseDate.Year == year && x.ExpenseDate.Month == month)
           .SumAsync(x => x.Amount);
        }
        public async Task<List<CategorySummary>> GetCategoryWise(int year, int month)
        {
            return await _context.Expenses
           .Where(x => x.ExpenseDate.Year == year && x.ExpenseDate.Month == month)
           .GroupBy(x => x.Category)
           .Select(g => new CategorySummary
           {
               Category = g.Key,
               Total = g.Sum(x => x.Amount)
           }).ToListAsync();
        }
        public async Task<PagedResult<Expense>> Search(
      string? category,
      DateTime? fromDate,
      DateTime? toDate,
      int pageNumber,
      int pageSize)
        {
            var query = _context.Expenses.AsQueryable();

            // Filter
            if (!string.IsNullOrEmpty(category))
                // query = query.Where(x => x.Category == category);
               // query = query.Where(x => x.Category.ToLower() == category.ToLower());
            if (Enum.TryParse<ExpenseCategory>(category, true, out var categoryEnum))
            {
                query = query.Where(x => x.Category == categoryEnum);
            }
            //else
            //{
            //    return new PagedResult<Expense>
            //    {
            //        Data = new List<Expense>(),
            //        TotalRecords = 0,
            //        PageNumber = pageNumber,
            //        PageSize = pageSize
            //    };
            //}
            if (fromDate.HasValue)
                query = query.Where(x => x.ExpenseDate >= fromDate.Value);

            if (toDate.HasValue)
                query = query.Where(x => x.ExpenseDate <= toDate.Value);

            // Total count
            var totalRecords = await query.CountAsync();

            // Pagination
            var data = await query
                .OrderByDescending(x => x.ExpenseDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<Expense>
            {
                TotalRecords = totalRecords,
                PageNumber = pageNumber,
                PageSize = pageSize,
                Data = data
            };
        }
        public async Task<bool> DeleteExpense(int id)
        {
            try
            {
                var expense = await _context.Expenses.FindAsync(id);

                if (expense == null)
                    return false;

                _context.Expenses.Remove(expense);
                await _context.SaveChangesAsync();

                return true;
            }
            catch
            {
                // log error later
                return false;
            }
        }
        public async Task<Expense?> UpdateExpense(int id, Expense expense)
        {
            var existingExpense = await _context.Expenses.FindAsync(id);
            if (existingExpense == null)
                return null;
            existingExpense.Category = expense.Category;
            existingExpense.Amount = expense.Amount;
            existingExpense.Description = expense.Description;
            existingExpense.ExpenseDate = expense.ExpenseDate;
            await _context.SaveChangesAsync();
            return existingExpense;
        }
        public async Task<byte[]> ExportFilteredPdf(string? category, DateTime? fromDate, DateTime? toDate)
        {
            var query = _context.Expenses.AsQueryable();

            // Apply Filters
            if (!string.IsNullOrEmpty(category))
                //query = query.Where(x => x.Category == category);
                if (Enum.TryParse<ExpenseCategory>(category, true, out var categoryEnum))
                {
                    query = query.Where(x => x.Category == categoryEnum);
                }
            //if (fromDate.HasValue)
            //    query = query.Where(x => x.ExpenseDate >= fromDate.Value);

            //if (toDate.HasValue)
            //    query = query.Where(x => x.ExpenseDate <= toDate.Value);
            if (fromDate.HasValue)
            {
                var startDate = fromDate.Value.Date;
                query = query.Where(x => x.ExpenseDate >= startDate);
            }

            if (toDate.HasValue)
            {
                var endDate = toDate.Value.Date.AddDays(1).AddTicks(-1);
                query = query.Where(x => x.ExpenseDate <= endDate);
            }
            var data = await query
    .OrderBy(x => x.ExpenseDate)
    .ToListAsync();

            var categoryTotals = await query
                .GroupBy(x => x.Category)
                .Select(g => new CategorySummary
                {
                    Category = g.Key,
                    Total = g.Sum(x => x.Amount)
                })
                .ToListAsync();

            var grandTotal = await query.SumAsync(x => x.Amount);
            //var data = await query
            //    .OrderBy(x => x.ExpenseDate)
            //    .ToListAsync();

            //// Category-wise totals
            //var categoryTotals = data
            //    .GroupBy(x => x.Category)
            //    .Select(g => new CategorySummary
            //    {
            //        Category = g.Key,
            //        Total = g.Sum(x => x.Amount)
            //    }).ToList();

            //var grandTotal = data.Sum(x => x.Amount);

            return _pdfService.GenerateFilteredReport(data, categoryTotals, grandTotal);
        }
    }
}
