using System.ComponentModel.DataAnnotations;
using BooksAPP.Domain;
using CORE.APP.Model;
using CORE.APP.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BooksAPP.Features.Authors;

//bu class hem author kayıt olurken daha öncesinde kayıt olup olmadığına bakar
//yoksa yeni author u adı ve sıyadını db ye kaydeder
//commandResponse ile geri bildirim sağlar yeni kullanıcıya bir id oluştururlur ne olduğu söylenir
public class AuthorCreateRequest : Request, IRequest<CommandResponse>
{
    [Required]
    public string FirstName { get; set; }
    
    [Required]
    public string LastName { get; set; }
}



public class AuthorCreateHandler: Service<Author>, IRequestHandler<AuthorCreateRequest, CommandResponse>
{

    public AuthorCreateHandler(BooksDb db) : base(db)
    {
        
    }

    public async Task<CommandResponse> Handle(AuthorCreateRequest request, CancellationToken cancellationToken)
    {
        if (await Query().AnyAsync(a => a.FirstName == request.FirstName.Trim() && a.LastName == request.LastName.Trim(), cancellationToken))
        {
            return Error("Author already exists!");
        }
        var entity = new Author
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            // Guid atamasını kaldırdık, Service<T>.Create metodu bunu halledecek.
        };

        await Create(entity, cancellationToken);

        return Success("Author created successfully.", entity.Id);
    }
}