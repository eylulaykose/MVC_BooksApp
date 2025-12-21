using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CORE.APP.Domain;

namespace BooksAPP.Domain;

public class Book: Entity
{
    [Required]
    [StringLength(200)] 
    public string Name { get; set; }
    
    public short? NumberOfPages { get; set; }
    
    public DateTime PublishDate { get; set; }
    
    public decimal Price { get; set; }
    
    public bool IsTopSeller { get; set; }
    
    public int AuthorId { get; set; }
    
    public Author Author { get; set; }
    
    public List<BookGenre> BookGenres { get; set; } = new List<BookGenre>(); 
    
    [NotMapped] 
    public List<int> GenreIds 
    {
        // Veritabanından okurken: BookGenres içindeki GenreId'leri alıp liste olarak döner.
        get => BookGenres.Select(bg => bg.GenreId).ToList();

        // Veri set ederken: Gelen int listesini (örn: [1,3]) alıp BookGenre nesnelerine çevirir.
        set => BookGenres = value.Select(gId => new BookGenre { GenreId = gId }).ToList();
    }
    
}