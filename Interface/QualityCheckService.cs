using ExpenceAPI.Models;

namespace ExpenceAPI.Interface
{
    public class QualityCheckService: IQualityCheckService
    {
        public readonly IQualityCheckRepository _repository;
        public QualityCheckService(IQualityCheckRepository repository)
        {
            _repository = repository;
        }
        public async Task<List<QualityCheck>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }
        public async Task<QualityCheck> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task AddAsync(QualityCheck model)
        {
            await _repository.AddAsync(model);
        }

        public async Task UpdateAsync(QualityCheck model)
        {
            await _repository.UpdateAsync(model);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        public async Task<(List<QualityCheck>, int)> SearchAsync(string keyword, string status, int page, int pageSize)
        {
            return await _repository.SearchAsync(keyword, status, page, pageSize);
        }

        public async Task<byte[]> ExportExcelAsync()
        {
            return await _repository.ExportExcelAsync();
        }
    }
}
