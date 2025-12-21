using System.ComponentModel.DataAnnotations;
using BooksAPP.Domain;
using CORE.APP.Model;
using CORE.APP.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BooksAPP.Features.Books;


public class BookCreateRequest : Request, IRequest<CommandResponse>
{
    // Kitap ismi zorunlu, en az 2 en çok 150 karakter.
    [Required, StringLength(150, MinimumLength = 2)] 
    public string Name { get; set; }

    // Sayfa sayısı 1 ile 5000 arasında olabilir.
    [Range(1, 5000)]
    public short? NumberOfPages { get; set; }

    [Required]
    public DateTime PublishDate { get; set; }

    // Fiyat negatif olamaz.
    [Range(0, 999999)] 
    public decimal Price { get; set; }

    public bool IsTopSeller { get; set; }
    
    // Yazar seçimi ZORUNLU (Bir kitabın yazarı olmalı)
    [Required]
    public int AuthorId { get; set; }
    
    // Tür seçimi opsiyonel ama liste boş gelirse hata vermesin diye initialize ediyoruz.
    public List<int> GenreIds { get; set; } = new List<int>();
}
public class BookCreateHandler : Service<Book>, IRequestHandler<BookCreateRequest, CommandResponse>
{ 
    public BookCreateHandler(BooksDb db) : base(db)
    {
    }
    
    public async Task<CommandResponse> Handle(BookCreateRequest request, CancellationToken cancellationToken)
    {
        // 1. VALIDATION: Aynı isimde kitap var mı? (Case-sensitive olmaması için Trim kullanıyoruz)
        if (await Query().AnyAsync(b => b.Name == request.Name.Trim(), cancellationToken))
            return Error("Book with the same name exists!");
        
        bool authorExists = await Query<Author>().AnyAsync(a => a.Id == request.AuthorId, cancellationToken);

        if (!authorExists)
        {
            return Error("Selected author not found!");
        }

        // 3. MAPPING & ENTITY OLUŞTURMA
        var entity = new Book
        {
            Name = request.Name.Trim(),
            NumberOfPages = request.NumberOfPages,
            PublishDate = request.PublishDate,
            Price = request.Price,
            IsTopSeller = request.IsTopSeller,
            AuthorId = request.AuthorId,
            GenreIds = request.GenreIds
            
        };

        await Create(entity, cancellationToken);
        return Success("Book created successfully.", entity.Id);
        
    }
}