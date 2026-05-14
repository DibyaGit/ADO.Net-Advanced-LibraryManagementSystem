using LibraryManagement.Data;
using LibraryManagement.Models;
using LibraryManagement.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddScoped<IAuthorRepository, AuthorRepository>();
builder.Services.AddScoped<IGenreRepository, GenreRepository>();

var app = builder.Build();

// Apply pending migrations and seed data on startup
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    try 
    {
        context.Database.Migrate();
        SeedData(context);
    }
    catch (Exception ex)
    {
        // Log the error and try to continue (common in dev environments)
        Console.WriteLine($"Database Migration/Seeding Error: {ex.Message}");
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Book}/{action=Index}/{id?}");

app.Run();

static void SeedData(ApplicationDbContext context)
{
    if (context.Authors.Any()) return; // Already seeded

    var authors = new List<Author>
    {
        new Author { Name = "George Orwell", Bio = "English novelist and essayist, famous for 1984 and Animal Farm." },
        new Author { Name = "J.K. Rowling", Bio = "British author best known for the Harry Potter series." },
        new Author { Name = "F. Scott Fitzgerald", Bio = "American novelist known for The Great Gatsby." }
    };

    var genres = new List<Genre>
    {
        new Genre { Name = "Dystopian Fiction", Description = "Fiction set in a dark, oppressive future society." },
        new Genre { Name = "Fantasy", Description = "Fiction involving magical elements and imaginary worlds." },
        new Genre { Name = "Classic Literature", Description = "Timeless works recognized for literary merit." }
    };

    context.Authors.AddRange(authors);
    context.Genres.AddRange(genres);
    context.SaveChanges();

    var books = new List<Book>
    {
        new Book { Title = "1984", ISBN = "978-0451524935", PublishDate = new DateTime(1949, 6, 8), AuthorId = authors[0].Id, GenreId = genres[0].Id },
        new Book { Title = "Animal Farm", ISBN = "978-0451526342", PublishDate = new DateTime(1945, 8, 17), AuthorId = authors[0].Id, GenreId = genres[0].Id },
        new Book { Title = "Harry Potter and the Sorcerer's Stone", ISBN = "978-0439708180", PublishDate = new DateTime(1997, 6, 26), AuthorId = authors[1].Id, GenreId = genres[1].Id },
        new Book { Title = "The Great Gatsby", ISBN = "978-0743273565", PublishDate = new DateTime(1925, 4, 10), AuthorId = authors[2].Id, GenreId = genres[2].Id }
    };

    context.Books.AddRange(books);
    context.SaveChanges();
}