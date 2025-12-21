using BooksAPP.Domain;
using CORE.APP.Model;
using CORE.APP.Services;
using MediatR;

namespace BooksAPP.Features.Authors;


public class AuthorQueryRequest : Request, IRequest<IQueryable<AuthorQueryResponse>>
{
    
}

//Sadece gerekli olanlar yazılır
public class AuthorQueryResponse : Response
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    
    public string FullName => $"{FirstName} {LastName}";
}
public class AuthorQueryHandler: Service<Author>, IRequestHandler<AuthorQueryRequest, IQueryable<AuthorQueryResponse>>
{
    
    
    public AuthorQueryHandler(BooksDb db) : base(db)
    {
        
    }
    
    public Task<IQueryable<AuthorQueryResponse>> Handle(AuthorQueryRequest request, CancellationToken cancellationToken)
    {
        var query = Query().Select(a => new AuthorQueryResponse
        {
            Id = a.Id,         
            Guid = a.Guid, // Eğer Author entity'sinde Guid string ise direkt atayabilirsin. Değilse .ToString()
            FirstName = a.FirstName, 
            LastName = a.LastName    
        });

        // İstersen sıralama ekleyebilirsin
        query = query.OrderBy(a => a.FirstName).ThenBy(a => a.LastName);

        return Task.FromResult(query);
    }
}