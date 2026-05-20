using LibraryManagement.Features.Data.Models;

namespace LibraryManagement.Features.Repositories.Interfaces
{
    public interface IAuthorRepository : IGenericRepository<Author>
    {
        Task<Author?> GetByNameAsync(string firstName, string lastName);
    }
}
