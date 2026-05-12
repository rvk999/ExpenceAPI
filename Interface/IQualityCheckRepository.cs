using ExpenceAPI.Models;
namespace ExpenceAPI.Interface

{
    public interface IQualityCheckRepository
    {
        Task <List<QualityCheck>> GetAllAsync();

        Task <QualityCheck> GetByIdAsync(int Id);

        Task AddAsync(QualityCheck model);

        Task  UpdateAsync(QualityCheck model);
        Task DeleteAsync(int Id);
        Task<(List <QualityCheck>,int)> SearchAsync(string Keyword,string Status,int Page, int PageSize);
        Task<byte[]> ExportExcelAsync();
    }
}
