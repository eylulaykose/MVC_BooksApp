using System.ComponentModel.DataAnnotations;
using BooksAPP.Domain;
using CORE.APP.Model;
using CORE.APP.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BooksAPP.Features.Genres;


public class GenreUpdateRequest : Request, IRequest<CommandResponse>
{
    [Required]
    public string Name { get; set; }
}
public class GenreUpdateHandler: Service<Genre>, IRequestHandler<GenreUpdateRequest, CommandResponse>
{
    public GenreUpdateHandler(BooksDb db) : base(db)
    {
        
    }

    public async Task<CommandResponse> Handle(GenreUpdateRequest request, CancellationToken cancellationToken)
    {
        var entity = await Query().SingleOrDefaultAsync(g => g.Id == request.Id, cancellationToken);

        if (entity == null)
        {
            return Error("Genre not found!");
        }

        // 2. Validasyon: İsim çakışması kontrolü (Kendisi hariç)
        if (await Query().AnyAsync(g => g.Id != request.Id && g.Name == request.Name.Trim(), cancellationToken))
        {
            return Error("Genre name already exists!");
        }

        // 3. Güncelleme
        entity.Name = request.Name.Trim();
        
        // Base sınıftaki Generic Update metodu
        await Update(entity, cancellationToken);
        
        return Success("Genre updated successfully.", entity.Id);
    }
}