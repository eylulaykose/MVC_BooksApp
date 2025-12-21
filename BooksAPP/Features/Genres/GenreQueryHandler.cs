using BooksAPP.Domain;
using CORE.APP.Model;
using CORE.APP.Services;
using MediatR;

namespace BooksAPP.Features.Genres;


public class GenreQueryRequest : Request, IRequest<IQueryable<GenreQueryResponse>>
{
    
}

public class GenreQueryResponse : Response
{
    public string Name { get; set; }
}
public class GenreQueryHandler: Service<Genre>, IRequestHandler<GenreQueryRequest, IQueryable<GenreQueryResponse>>
{
    public GenreQueryHandler(BooksDb db) : base(db)
    {
        
    }
    public Task<IQueryable<GenreQueryResponse>> Handle(GenreQueryRequest request, CancellationToken cancellationToken)
    {
        // Service<Genre> üzerinden Query() çağırıyoruz.
        var query = Query().Select(genreEntity => new GenreQueryResponse
        {
            Id = genreEntity.Id,
            Guid = genreEntity.Guid, // Guid string ise direkt ata, değilse .ToString()
            Name = genreEntity.Name
        });

        // İsme göre sıralama eklemek iyi bir pratiktir
        query = query.OrderBy(g => g.Name);

        return Task.FromResult(query);
    }
}