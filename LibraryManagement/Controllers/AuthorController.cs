using LibraryManagement.Models;
using LibraryManagement.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers;

public class AuthorController : Controller
{
    private readonly IAuthorRepository _authorRepo;

    public AuthorController(IAuthorRepository authorRepo)
    {
        _authorRepo = authorRepo;
    }

    // Returns the Authors management page (View)
    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var authors = await _authorRepo.GetAllAsync();
            return Json(new
            {
                success = true,
                data = authors.Select(a => new { a.Id, a.Name, a.Bio })
            });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Error loading authors: " + ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var author = await _authorRepo.GetByIdAsync(id);
            if (author == null)
                return Json(new { success = false, message = "Author not found." });

            return Json(new { success = true, data = new { author.Id, author.Name, author.Bio } });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Error fetching author: " + ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Author author)
    {
        try
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Invalid author data." });

            await _authorRepo.AddAsync(author);
            return Json(new { success = true, message = "Author added successfully.", data = new { author.Id, author.Name, author.Bio } });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Error creating author: " + ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> Edit([FromBody] Author author)
    {
        try
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Invalid author data." });

            var existing = await _authorRepo.GetByIdAsync(author.Id);
            if (existing == null)
                return Json(new { success = false, message = "Author not found." });

            existing.Name = author.Name;
            existing.Bio = author.Bio;

            await _authorRepo.UpdateAsync(existing);
            return Json(new { success = true, message = "Author updated successfully.", data = new { existing.Id, existing.Name, existing.Bio } });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Error updating author: " + ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var author = await _authorRepo.GetByIdAsync(id);
            if (author == null)
                return Json(new { success = false, message = "Author not found." });

            await _authorRepo.DeleteAsync(id);
            return Json(new { success = true, message = "Author deleted successfully." });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Error deleting author: " + ex.Message });
        }
    }
}