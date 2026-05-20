using LibraryManagement.Features.Data;
using LibraryManagement.Features.Data.Models;
using LibraryManagement.Features.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace LibraryManagement.Features.Repositories.Implementations
{
    public class UserRepository: GenericRepository<User>, IUserRepository
    {

        public UserRepository(AppDbContext context) : base(context) { }

        public async Task<User?> GetByUsernameAsync(string username) =>
            await _dbSet.FirstOrDefaultAsync(u =>
                u.Username.ToLower() == username.ToLower());

    }
}
