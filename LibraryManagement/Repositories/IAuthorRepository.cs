using LibraryManagement.Models;

namespace LibraryManagement.Repositories;

public interface IAuthorRepository : IGenericRepository<Author>
{
    Task<IEnumerable<Author>> GetAllWithBooksAsync();
}