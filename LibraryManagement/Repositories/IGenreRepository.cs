using LibraryManagement.Models;

namespace LibraryManagement.Repositories;

public interface IGenreRepository : IGenericRepository<Genre>
{
    Task<IEnumerable<Genre>> GetAllWithBooksAsync();
}