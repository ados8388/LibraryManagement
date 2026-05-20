using LibraryManagement.Features.Data.Models;

namespace LibraryManagement.Features.Repositories.Interfaces
{
    public interface IReturnRepository : IGenericRepository<Return>
    {
        Task<List<Return>> GetAllWithDetailsAsync();
        Task<Return?> GetByBorrowIdAsync(int borrowId);
    }
}
