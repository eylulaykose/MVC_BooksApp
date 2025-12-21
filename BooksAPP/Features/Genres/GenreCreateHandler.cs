using System.ComponentModel.DataAnnotations;
using BooksAPP.Domain;
using CORE.APP.Model;
using CORE.APP.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BooksAPP.Features.Genres;


public class GenreCreateRequest : Request, IRequest<CommandResponse>
{
    [Required]
    public string Name { get; set; }
}

public class GenreCreateHandler: Service<Genre>, IRequestHandler<GenreCreateRequest, CommandResponse>
{
    public GenreCreateHandler(BooksDb db) : base(db)
    {
        
    }

    public async Task<CommandResponse> Handle(GenreCreateRequest request, CancellationToken cancellationToken)
    {
        if (await Query().AnyAsync(g => g.Name == request.Name.Trim(), cancellationToken))
        {
            return Error("Genre already exists!");
        }
        
        // 2. Mapping
        var entity = new Genre
        {
            Name = request.Name.Trim(),
            // Guid ataması Service<T>.Create içinde otomatik yapılıyor.
        };
        
        // 3. Kayıt
        // Base sınıftaki Generic Create metodu.
        await Create(entity, cancellationToken);
        
        return Success("Genre created successfully.", entity.Id);
    }
}