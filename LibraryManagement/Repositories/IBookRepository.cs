using LibraryManagement.Models;

namespace LibraryManagement.Repositories;

public interface IBookRepository : IGenericRepository<Book>
{
    Task<IEnumerable<Book>> GetAllWithDetailsAsync();
    Task<Book?> GetByIdWithDetailsAsync(int id);
    Task<IEnumerable<Book>> GetFilteredAsync(string? search, int? authorId, int? genreId, int page = 1, int pageSize = 10);
    Task<int> GetFilteredCountAsync(string? search, int? authorId, int? genreId);
}