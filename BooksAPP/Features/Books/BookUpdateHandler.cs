using System.ComponentModel.DataAnnotations;
using BooksAPP.Domain;
using CORE.APP.Model;
using CORE.APP.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Users.APP.Features.Users;

namespace BooksAPP.Features.Books;


public class BookUpdateRequest : Request, IRequest<CommandResponse>
{
    [Required, StringLength(150, MinimumLength = 2)]
    public string Name { get; set; }

    [Range(1, 5000)]
    public short? NumberOfPages { get; set; }

    [Required]
    public DateTime PublishDate { get; set; }

    [Range(0, 999999)]
    public decimal Price { get; set; }

    public bool IsTopSeller { get; set; }

    [Required]
    public int AuthorId { get; set; } // Kitabın yazarı değişmiş olabilir

    public List<int> GenreIds { get; set; } = new List<int>();
    
}

public class BookUpdateHandler : Service<Book>, IRequestHandler<BookUpdateRequest, CommandResponse>
{
    
    public BookUpdateHandler(BooksDb db) : base(db)
    {
    }

    public async Task<CommandResponse> Handle(BookUpdateRequest request, CancellationToken cancellationToken)
    {
        var entity = await Query()
            .Include(b => b.BookGenres) 
            .SingleOrDefaultAsync(b => b.Id == request.Id, cancellationToken);

        if (entity == null)
            return Error("Book not found!");
        
        // 2. İsim Kontrolü
        if (await Query().AnyAsync(b => b.Id != request.Id && b.Name == request.Name.Trim(), cancellationToken))
            return Error("Book name already exists!");
        
        // 3. Yazar Kontrolü
        // _db.Authors yerine Query<Author>() kullandık.
        if (!await Query<Author>().AnyAsync(a => a.Id == request.AuthorId, cancellationToken))
            return Error("Selected author not found!");
        
        // 4. İlişkileri Temizle (Many-to-Many)
        // Service<T> içindeki "Delete<TRelationalEntity>" metodunu kullanıyoruz.
        // Bu metod veritabanından bu listeyi silmek için işaretler.
        Delete<BookGenre>(entity.BookGenres.ToList());
        
        // 5. Yeni Verileri Ata
        entity.GenreIds = request.GenreIds; // [NotMapped] logic çalışır
        entity.Name = request.Name.Trim();
        entity.NumberOfPages = request.NumberOfPages;
        entity.PublishDate = request.PublishDate;
        entity.Price = request.Price;
        entity.IsTopSeller = request.IsTopSeller;
        entity.AuthorId = request.AuthorId;
        
        // 6. Güncelle ve Kaydet
        // Base sınıftaki Update metodu SaveChangesAsync'i de çağırır.
        await Update(entity, cancellationToken);

        return Success("Book updated successfully.", entity.Id);
    }
}
