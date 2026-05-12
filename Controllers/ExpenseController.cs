using ExpenceAPI.Interface;
using ExpenceAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace ExpenceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExpenseController : ControllerBase
    {
        public readonly IExpenseService _expenseService;

        public ExpenseController(IExpenseService expenseService)
        {
            _expenseService = expenseService;
        }

        [HttpPost]
        public async Task<IActionResult> AddExpense(Expense expense)
        {
            var result = await _expenseService.AddExpense(expense);
            return Ok(result);
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _expenseService.GetAll());
        }
        [HttpGet("daily/{date}")]
        public async Task<IActionResult> GetDailyTotal(DateTime date)
        {
            var total = await _expenseService.GetDailyTotal(date);
            return Ok(total);
        }
        [HttpGet("monthly/{year}/{month}")]
        public async Task<IActionResult> GetMonthlyTotal(int year, int month)
        {
            var total = await _expenseService.GetMonthlyTotal(year, month);
            return Ok(total);
        }

        [HttpGet("monthly-category/{year}/{month}")]
        public async Task<IActionResult> CategoryWise(int year, int month)
        {
            var data = await _expenseService.GetCategoryWise(year, month);
            return Ok(data);
        }
        [HttpGet("search")]
        public async Task<IActionResult> Search(
    string? category,
    DateTime? fromDate,
    DateTime? toDate,
    int pageNumber = 1,
    int pageSize = 10)
        {
            var result = await _expenseService.Search(
                category, fromDate, toDate, pageNumber, pageSize);

            return Ok(result);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var isDeleted = await _expenseService.DeleteExpense(id);

            if (!isDeleted)
                return NotFound("Expense not found");

            return Ok("Deleted successfully");
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Expense expense)
        {
            if (id != expense.Id)
                return BadRequest("ID mismatch");
            var result = await _expenseService.UpdateExpense(id, expense);
            if (result == null)
                return NotFound("Expense not found");
            return Ok(result);
        }
        [HttpGet("export-filtered")]
        public async Task<IActionResult> ExportFiltered(
    string? category,
    DateTime? fromDate,
    DateTime? toDate)
        {
            var pdf = await _expenseService.ExportFilteredPdf(category, fromDate, toDate);

            return File(pdf, "application/pdf", "FilteredExpenseReport.pdf");
        }
    }
}
