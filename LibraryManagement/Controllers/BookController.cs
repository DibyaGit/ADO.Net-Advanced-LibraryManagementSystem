using LibraryManagement.Models;
using LibraryManagement.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LibraryManagement.Controllers;

public class BookController : Controller
{
    private readonly IBookRepository _bookRepo;
    private readonly IAuthorRepository _authorRepo;
    private readonly IGenreRepository _genreRepo;

    public BookController(IBookRepository bookRepo, IAuthorRepository authorRepo, IGenreRepository genreRepo)
    {
        _bookRepo = bookRepo;
        _authorRepo = authorRepo;
        _genreRepo = genreRepo;
    }

    public async Task<IActionResult> Index()
    {
        var authors = await _authorRepo.GetAllAsync();
        var genres = await _genreRepo.GetAllAsync();
        ViewBag.Authors = new SelectList(authors, "Id", "Name");
        ViewBag.Genres = new SelectList(genres, "Id", "Name");
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> GetBooks(string? search, int? authorId, int? genreId, int page = 1, int pageSize = 10)
    {
        try
        {
            var books = await _bookRepo.GetFilteredAsync(search, authorId, genreId, page, pageSize);
            var totalCount = await _bookRepo.GetFilteredCountAsync(search, authorId, genreId);
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            return Json(new
            {
                success = true,
                data = books.Select(b => new
                {
                    b.Id,
                    b.Title,
                    b.ISBN,
                    PublishDate = b.PublishDate.ToString("yyyy-MM-dd"),
                    AuthorName = b.Author?.Name ?? "N/A",
                    GenreName = b.Genre?.Name ?? "N/A"
                }),
                totalPages,
                currentPage = page,
                totalCount
            });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Failed to load books: " + ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var book = await _bookRepo.GetByIdWithDetailsAsync(id);
            if (book == null)
                return Json(new { success = false, message = "Book not found." });

            return Json(new
            {
                success = true,
                data = new
                {
                    book.Id,
                    book.Title,
                    book.ISBN,
                    PublishDate = book.PublishDate.ToString("yyyy-MM-dd"),
                    book.AuthorId,
                    book.GenreId
                }
            });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Error fetching book: " + ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Book book)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage);
                return Json(new { success = false, message = string.Join("; ", errors) });
            }

            await _bookRepo.AddAsync(book);
            var saved = await _bookRepo.GetByIdWithDetailsAsync(book.Id);

            return Json(new
            {
                success = true,
                message = "Book added successfully.",
                data = new
                {
                    saved!.Id,
                    saved.Title,
                    saved.ISBN,
                    PublishDate = saved.PublishDate.ToString("yyyy-MM-dd"),
                    AuthorName = saved.Author?.Name ?? "N/A",
                    GenreName = saved.Genre?.Name ?? "N/A"
                }
            });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Error creating book: " + ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> Edit([FromBody] Book book)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage);
                return Json(new { success = false, message = string.Join("; ", errors) });
            }

            var existing = await _bookRepo.GetByIdAsync(book.Id);
            if (existing == null)
                return Json(new { success = false, message = "Book not found." });

            existing.Title = book.Title;
            existing.ISBN = book.ISBN;
            existing.PublishDate = book.PublishDate;
            existing.AuthorId = book.AuthorId;
            existing.GenreId = book.GenreId;

            await _bookRepo.UpdateAsync(existing);
            var updated = await _bookRepo.GetByIdWithDetailsAsync(book.Id);

            return Json(new
            {
                success = true,
                message = "Book updated successfully.",
                data = new
                {
                    updated!.Id,
                    updated.Title,
                    updated.ISBN,
                    PublishDate = updated.PublishDate.ToString("yyyy-MM-dd"),
                    AuthorName = updated.Author?.Name ?? "N/A",
                    GenreName = updated.Genre?.Name ?? "N/A"
                }
            });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Error updating book: " + ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var book = await _bookRepo.GetByIdAsync(id);
            if (book == null)
                return Json(new { success = false, message = "Book not found." });

            await _bookRepo.DeleteAsync(id);
            return Json(new { success = true, message = "Book deleted successfully." });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Error deleting book: " + ex.Message });
        }
    }
}