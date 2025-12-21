using BooksAPP.Domain;
using CORE.APP.Model;
using CORE.APP.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BooksAPP.Features.Genres;

public class GenreDeleteRequest : Request, IRequest<CommandResponse>
{
    
}
public class GenreDeleteHandler: Service<Genre>, IRequestHandler<GenreDeleteRequest, CommandResponse>
{
    public GenreDeleteHandler(BooksDb db) : base(db)
    {
        
    }
    public async Task<CommandResponse> Handle(GenreDeleteRequest request, CancellationToken cancellationToken)
    {
        var entity = await Query()
            .Include(g => g.BookGenres) 
            .SingleOrDefaultAsync(g => g.Id == request.Id, cancellationToken);

        if (entity == null)
            return Error("Genre not found!");

        // 2. İlişki Kontrolü: Kitabı varsa silme
        if (entity.BookGenres.Any()) // .Count > 0 yerine Any() daha performanslıdır
            return Error("Genre can't be deleted because it has related books!");

        // 3. Silme
        // Base sınıftaki Generic Delete metodu
        await Delete(entity, cancellationToken);

        return Success("Genre deleted successfully.", entity.Id);
    }
}