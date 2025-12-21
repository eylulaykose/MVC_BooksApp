using BooksAPP.Domain;
using CORE.APP.Model;
using CORE.APP.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BooksAPP.Features.Books;

public class BookQueryRequest : Request, IRequest<IQueryable<BookQueryResponse>>
{
    // Kitap adına göre ara
    public string Name { get; set; }

    // Fiyat aralığı (En az - En çok)
    public decimal? PriceMin { get; set; }
    public decimal? PriceMax { get; set; }

    // Yazara göre filtrele
    public int? AuthorId { get; set; }
    
    // Türe göre filtrele (YENİ EKLENDİ - Çok işe yarar)
    public int? GenreId { get; set; }

    // Çok satan mı?
    public bool? IsTopSeller { get; set; }
    
    // Yayın tarihi aralığı
    public DateTime? PublishDateStart { get; set; }
    public DateTime? PublishDateEnd { get; set; }
}

public class BookQueryResponse : Response
{
    public string Name { get; set; }
    public decimal Price { get; set; }
    public bool IsTopSeller { get; set; }
    public DateTime PublishDate { get; set; }
    
    // İlişkisel Veriler
    public int AuthorId { get; set; }
    public string AuthorName { get; set; } 
    public string GenreNames { get; set; } // "Dram, Komedi" şeklinde gelecek

    // Formatlanmış Veriler (UI Dostu)
    public string PriceF => Price.ToString("C2"); // 150.00 ₺
    public string PublishDateF => PublishDate.ToShortDateString(); // 14.12.2025
    public string IsTopSellerF => IsTopSeller ? "Yes" : "No";
}

public class BookQueryHandler : Service<Book>, IRequestHandler<BookQueryRequest, IQueryable<BookQueryResponse>>
{
    
    public BookQueryHandler(DbContext db) : base(db)
    {
    }

    public Task<IQueryable<BookQueryResponse>> Handle(BookQueryRequest request, CancellationToken cancellationToken)
    {
        // _db.Books yerine Query() kullanıyoruz.
        var query = Query();
        
        // İlişkileri dahil et
        query = query.Include(b => b.Author)
            .Include(b => b.BookGenres).ThenInclude(bg => bg.Genre);

        // FİLTRELEME
        if (!string.IsNullOrWhiteSpace(request.Name))
            query = query.Where(b => b.Name.Contains(request.Name.Trim()));

        if (request.PriceMin.HasValue)
            query = query.Where(b => b.Price >= request.PriceMin.Value);
        
        if (request.PriceMax.HasValue)
            query = query.Where(b => b.Price <= request.PriceMax.Value);

        if (request.AuthorId.HasValue)
            query = query.Where(b => b.AuthorId == request.AuthorId.Value);

        if (request.GenreId.HasValue)
            query = query.Where(b => b.BookGenres.Any(bg => bg.GenreId == request.GenreId.Value));

        if (request.IsTopSeller.HasValue)
            query = query.Where(b => b.IsTopSeller == request.IsTopSeller.Value);
        
        if (request.PublishDateStart.HasValue)
            query = query.Where(b => b.PublishDate >= request.PublishDateStart.Value);
            
        if (request.PublishDateEnd.HasValue)
            query = query.Where(b => b.PublishDate <= request.PublishDateEnd.Value);

        // PROJECTION (Select)
        var responseQuery = query.Select(b => new BookQueryResponse
        {
            Id = b.Id,
            Guid = b.Guid.ToString(), // ToString() unutma
            Name = b.Name,
            Price = b.Price,
            IsTopSeller = b.IsTopSeller,
            PublishDate = b.PublishDate,
            
            AuthorId = b.AuthorId,
            AuthorName = b.Author.FirstName + " " + b.Author.LastName,
            
            GenreNames = string.Join(", ", b.BookGenres.Select(bg => bg.Genre.Name))
        });

        // Sıralama
        responseQuery = responseQuery.OrderByDescending(x => x.PublishDate);

        return Task.FromResult(responseQuery);

    
    }
}
    