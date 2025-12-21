using System.ComponentModel.DataAnnotations;
using BooksAPP.Domain;
using CORE.APP.Model;
using CORE.APP.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BooksAPP.Features.Authors;



public class AuthorUpdateRequest : Request, IRequest<CommandResponse>
{
    [Required]
    public string FirstName { get; set; }
    
    [Required]
    public string LastName { get; set; }
}
public class AuthorUpdateHandler: Service<Author>, IRequestHandler<AuthorUpdateRequest, CommandResponse>
{
    public AuthorUpdateHandler(BooksDb db) : base(db)
    {
        
    }

    public async Task<CommandResponse> Handle(AuthorUpdateRequest request, CancellationToken cancellationToken)
    {
        var entity = await Query().SingleOrDefaultAsync(a => a.Id == request.Id, cancellationToken);
        
        if (entity == null)
        {
            return Error("Author not found!");
        }
        
        // 2. Mükerrer Kayıt Kontrolü (Opsiyonel ama iyi olur)
        // Kendisi HARİÇ (Id != request.Id) aynı isimde başka yazar var mı?
        if (await Query().AnyAsync(a => a.Id != request.Id && a.FirstName == request.FirstName.Trim() && a.LastName == request.LastName.Trim(), cancellationToken))
        {
            return Error("Author name already exists!");
        }
        
        // 3. Güncelle
        entity.FirstName = request.FirstName.Trim();
        entity.LastName = request.LastName.Trim();
        
        // Generic Update metodu
        await Update(entity, cancellationToken);
        
        return Success("Author updated successfully.", entity.Id);
    }

}