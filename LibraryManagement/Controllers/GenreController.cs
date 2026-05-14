using LibraryManagement.Models;
using LibraryManagement.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers;

public class GenreController : Controller
{
    private readonly IGenreRepository _genreRepo;

    public GenreController(IGenreRepository genreRepo)
    {
        _genreRepo = genreRepo;
    }

    // Returns the Genres management page (View)
    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var genres = await _genreRepo.GetAllAsync();
            return Json(new
            {
                success = true,
                data = genres.Select(g => new { g.Id, g.Name, g.Description })
            });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Error loading genres: " + ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var genre = await _genreRepo.GetByIdAsync(id);
            if (genre == null)
                return Json(new { success = false, message = "Genre not found." });

            return Json(new { success = true, data = new { genre.Id, genre.Name, genre.Description } });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Error fetching genre: " + ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Genre genre)
    {
        try
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Invalid genre data." });

            await _genreRepo.AddAsync(genre);
            return Json(new { success = true, message = "Genre added successfully.", data = new { genre.Id, genre.Name, genre.Description } });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Error creating genre: " + ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> Edit([FromBody] Genre genre)
    {
        try
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Invalid genre data." });

            var existing = await _genreRepo.GetByIdAsync(genre.Id);
            if (existing == null)
                return Json(new { success = false, message = "Genre not found." });

            existing.Name = genre.Name;
            existing.Description = genre.Description;

            await _genreRepo.UpdateAsync(existing);
            return Json(new { success = true, message = "Genre updated successfully.", data = new { existing.Id, existing.Name, existing.Description } });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Error updating genre: " + ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var genre = await _genreRepo.GetByIdAsync(id);
            if (genre == null)
                return Json(new { success = false, message = "Genre not found." });

            await _genreRepo.DeleteAsync(id);
            return Json(new { success = true, message = "Genre deleted successfully." });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Error deleting genre: " + ex.Message });
        }
    }
}