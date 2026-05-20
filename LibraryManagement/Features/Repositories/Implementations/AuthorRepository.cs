using LibraryManagement.Features.Data;
using LibraryManagement.Features.Data.Models;
using LibraryManagement.Features.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Features.Repositories.Implementations
{
    public class AuthorRepository : GenericRepository<Author>, IAuthorRepository
    {
        public AuthorRepository(AppDbContext context) : base(context) { }

        public async Task<Author?> GetByNameAsync(string firstName, string lastName) =>
            await _dbSet.FirstOrDefaultAsync(a =>
                a.FirstName.ToLower() == firstName.ToLower() &&
                a.LastName.ToLower() == lastName.ToLower());



    }
}
