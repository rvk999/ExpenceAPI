using ExpenceAPI.Interface;
using ExpenceAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;
namespace ExpenceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class QualityController : Controller
    {
        private IQualityCheckService _Service;
        public QualityController(IQualityCheckService service)
        {

            _Service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _Service.GetAllAsync());
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _Service.GetByIdAsync(id);
            if (result == null)
                return NotFound();
            return Ok(result);
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] QualityCheck model)
        {
            model.CreatedDate = DateTime.UtcNow;
            await _Service.AddAsync(model);
            return Ok(model);
        }
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] QualityCheck model)
        {
            await _Service.UpdateAsync(model);
            return Ok(model);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _Service.DeleteAsync(id);
            return Ok();
        }
        [HttpGet("search")]
        public async Task<IActionResult> Search(
            string? keyword,
            string? status,
            int page = 1,
            int pageSize = 10)
        {
            var result= await _Service.SearchAsync(keyword, status, page, pageSize);
            return Ok(new
            {
                TotalCount = result.Item2,
                Data = result.Item1
            });
        }
        [HttpGet("export")]
        public async Task<IActionResult> ExportExcel()
        {
            var bytes =
                await _Service.ExportExcelAsync();

            return File(
                bytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"QC_Report_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
        }

    }
}
