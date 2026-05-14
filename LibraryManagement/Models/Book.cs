using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagement.Models;

public class Book
{
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string ISBN { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Date)]
    public DateTime PublishDate { get; set; }

    [ForeignKey("Author")]
    public int AuthorId { get; set; }
    public Author? Author { get; set; }

    [ForeignKey("Genre")]
    public int GenreId { get; set; }
    public Genre? Genre { get; set; }
}