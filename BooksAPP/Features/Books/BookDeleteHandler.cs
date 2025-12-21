using BooksAPP.Domain;
using CORE.APP.Model;
using CORE.APP.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BooksAPP.Features.Books;


public class BookDeleteRequest : Request, IRequest<CommandResponse>
{
    
}
public class BookDeleteHandler: Service<Book>, IRequestHandler<BookDeleteRequest, CommandResponse>
{
    public BookDeleteHandler(DbContext db) : base(db)
    {
    }
    protected override IQueryable<Book> Query(bool isNoTracking = true)
    {
        return base.Query(isNoTracking).Include(b => b.BookGenres);
    }

    public async Task<CommandResponse> Handle(BookDeleteRequest request, CancellationToken cancellationToken)
    {
        var entity = await Query(false).SingleOrDefaultAsync(b => b.Id == request.Id, cancellationToken);

        // 2. KAYIT KONTROLÜ
        if (entity is null)
            return Error("Book not found!");
        
        Delete(entity.BookGenres); 
        await Delete(entity, cancellationToken); 
        return Success("User deleted successfully.", entity.Id);
    }
}