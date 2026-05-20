using LibraryManagement.Features.Data.Models;

namespace LibraryManagement.Features.Services.Interfaces
{
    public interface IBorrowService
    {
        Task<List<Borrow>> GetAllWithDetailsAsync();
        Task<Borrow?> GetByIdWithDetailsAsync(int id);
        Task<List<Borrow>> GetByUserIdAsync(int userId);
        Task BorrowBookAsync(int userId, int bookId, DateTime dueDate);
        Task UpdateAsync(Borrow borrow);
        Task DeleteAsync(int id);
        Task MarkOverdueAsync();
    }
}
