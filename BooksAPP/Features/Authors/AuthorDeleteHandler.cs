using BooksAPP.Domain;
using CORE.APP.Model;
using CORE.APP.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BooksAPP.Features.Authors;

//id just using so no need to add any entity
public class AuthorDeleteRequest : Request, IRequest<CommandResponse>
{
    
}

public class AuthorDeleteHandler: Service<Author>, IRequestHandler<AuthorDeleteRequest, CommandResponse>
{
    public AuthorDeleteHandler(BooksDb db) : base(db)
    {
        
    }

    public async Task<CommandResponse> Handle(AuthorDeleteRequest request, CancellationToken cancellationToken)
    {
        var entity = await Query()
            .Include(a => a.Books)
            .SingleOrDefaultAsync(a => a.Id == request.Id, cancellationToken);
        
        if (entity is null)
            return Error("Author not found!");
        
        // 2. İlişki Kontrolü
        // Eğer yazarın kitabı varsa silinmesini engelliyoruz.
        if (entity.Books.Any()) 
            return Error("Author can't be deleted because it has related books!");
        
        // 3. Silme
        // Generic Delete metodu
        await Delete(entity, cancellationToken);
        
        return Success("Author deleted successfully.", entity.Id);
    }
}