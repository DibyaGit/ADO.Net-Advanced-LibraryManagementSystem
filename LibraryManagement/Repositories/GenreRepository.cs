using LibraryManagement.Data;
using LibraryManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Repositories;

public class GenreRepository : GenericRepository<Genre>, IGenreRepository
{
    public GenreRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Genre>> GetAllWithBooksAsync()
    {
        return await _context.Genres
            .Include(g => g.Books)
            .OrderBy(g => g.Name)
            .ToListAsync();
    }
}