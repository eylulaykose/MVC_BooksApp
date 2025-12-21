using System.ComponentModel.DataAnnotations;
using CORE.APP.Model;
using CORE.APP.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Users.APP.Domain;

namespace Users.APP.Features.Groups;


public class GroupUpdateRequest : Request, IRequest<CommandResponse>
{
    
    [Required, StringLength(100)]
    public string Title { get; set; }
}
public class GroupUpdateHandler: Service<Group>, IRequestHandler<GroupUpdateRequest, CommandResponse>
{
    public GroupUpdateHandler(UsersDb db) : base(db)
    {
        
    }

    public async Task<CommandResponse> Handle(GroupUpdateRequest request, CancellationToken cancellationToken)
    {
        // 1. Kaydı Bul
        var entity = await Query().SingleOrDefaultAsync(g => g.Id == request.Id, cancellationToken);
        if (entity is null)
            return Error("Group not found!");
            
        // 2. İsim Kontrolü (Kendisi hariç)
        if (await Query().AnyAsync(g => g.Id != request.Id && g.Title == request.Title.Trim(), cancellationToken))
            return Error("Group with the same title exists!");

        // 3. Güncelle
        entity.Title = request.Title.Trim();

        // Generic Update metodu
        await Update(entity, cancellationToken);
        return Success("Group updated successfully.", entity.Id);
    }
}