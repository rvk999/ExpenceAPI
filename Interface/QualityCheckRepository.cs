using ExpenceAPI.Models;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;

namespace ExpenceAPI.Interface
{
    public class QualityCheckRepository:IQualityCheckRepository
    {
        private readonly AppDbContext _context;
        public QualityCheckRepository(AppDbContext context) { 
          _context= context;
        }


        public async Task<List<QualityCheck>> GetAllAsync()
        {
            return await _context.QualityChecks.ToListAsync();
        }
        public async Task<QualityCheck> GetByIdAsync(int id)
        {
            return await _context.QualityChecks.FindAsync(id);
        }
        public async Task AddAsync(QualityCheck model)
        {
            await _context.QualityChecks.AddAsync(model);

            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(QualityCheck model)
        {
            _context.QualityChecks.Update(model);

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.QualityChecks
                .FindAsync(id);

            if (entity != null)
            {
                _context.QualityChecks.Remove(entity);

                await _context.SaveChangesAsync();
            }
        }

        public async Task<(List<QualityCheck>, int)> SearchAsync(
            string keyword,
            string status,
            int page,
            int pageSize)
        {
            var query = _context.QualityChecks.AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x =>
                    x.SIGAssignee.Contains(keyword) ||
                    x.Comments.Contains(keyword) ||
                    x.QcCheckBy.Contains(keyword) ||
                    x.ZendeskTicketId.ToString()
                        .Contains(keyword));
            }

            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(x =>
                    x.Status == status);
            }

            var total = await query.CountAsync();

            var data = await query
                .OrderByDescending(x => x.CreatedDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (data, total);
        }
        public async Task<byte[]> ExportExcelAsync()
        {
            var data = await _context.QualityChecks
                .OrderByDescending(x => x.CreatedDate)
                .ToListAsync();

            //  ExcelPackage.LicenseContext =
            // LicenseContext.NonCommercial;
            ExcelPackage.License.SetNonCommercialPersonal("Ravi");

            using var package = new ExcelPackage();

            var worksheet =
                package.Workbook.Worksheets
                    .Add("QC Report");

            // Headers

            worksheet.Cells[1, 1].Value = "Zendesk Ticket";
            worksheet.Cells[1, 2].Value = "Support Assignee";
            worksheet.Cells[1, 3].Value = "SIG Assignee";
            worksheet.Cells[1, 4].Value = "Customer";
            worksheet.Cells[1, 5].Value = "Priority";
            worksheet.Cells[1, 6].Value = "Status";
            worksheet.Cells[1, 7].Value = "QC Check For";
            worksheet.Cells[1, 8].Value = "QC Check By";
            worksheet.Cells[1, 9].Value = "Created Date";
            worksheet.Cells[1, 10].Value = "Comments";

            using (var range = worksheet.Cells[1, 1, 1, 10])
            {
                range.Style.Font.Bold = true;

                range.Style.Fill.PatternType =
                    ExcelFillStyle.Solid;

                range.Style.Fill.BackgroundColor
                    .SetColor(Color.LightBlue);
            }

            int row = 2;

            foreach (var item in data)
            {
                var ticketUrl =
                    $"https://elemica.zendesk.com/agent/tickets/{item.ZendeskTicketId}";

                worksheet.Cells[row, 1].Hyperlink =
                    new Uri(ticketUrl);

                worksheet.Cells[row, 1].Value =
                    item.ZendeskTicketId;

                worksheet.Cells[row, 1].Style.Font.UnderLine = true;

                worksheet.Cells[row, 1].Style.Font.Color
                    .SetColor(Color.Blue);

                worksheet.Cells[row, 2].Value =
                    item.SupportAssginee;

                worksheet.Cells[row, 3].Value =
                    item.SIGAssignee;

                worksheet.Cells[row, 4].Value =
                    item.Customer;

                worksheet.Cells[row, 5].Value =
                    item.Priority;

                worksheet.Cells[row, 6].Value =
                    item.Status;

                worksheet.Cells[row, 7].Value =
                    item.QcCheckFor;

                worksheet.Cells[row, 8].Value =
                    item.QcCheckBy;
                worksheet.Cells[row, 9].Value =
                   item.CreatedDate.HasValue
                       ? item.CreatedDate.Value.ToString("dd-MM-yyyy")
                       : string.Empty;
                //worksheet.Cells[row, 9].Value =
                //    item.Comments;
                worksheet.Cells[row, 10].Value =
    item.Comments?
        .Replace("\n", Environment.NewLine);

                worksheet.Cells[row, 10].Style.WrapText = true;

                worksheet.Cells[row, 10].Style.VerticalAlignment =
                    ExcelVerticalAlignment.Top;
                worksheet.Row(row).Style.VerticalAlignment =
       ExcelVerticalAlignment.Top;
                 worksheet.Column(10).Width = 260;

                //worksheet.Row(row).Height = 150;



                row++;
            }

            worksheet.Cells.AutoFitColumns();

            worksheet.View.FreezePanes(2, 1);

            worksheet.Cells["A1:J1"].AutoFilter = true;

            return package.GetAsByteArray();
        }

    }
}
