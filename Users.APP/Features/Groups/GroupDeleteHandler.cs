using CORE.APP.Model;
using CORE.APP.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Users.APP.Domain;

namespace Users.APP.Features.Groups;


public class GroupDeleteRequest : Request, IRequest<CommandResponse>
{
    
}
public class GroupDeleteHandler: Service<Group>, IRequestHandler<GroupDeleteRequest, CommandResponse>
{
    public GroupDeleteHandler(UsersDb db) : base(db)
    {
    }
    public async Task<CommandResponse> Handle(GroupDeleteRequest request, CancellationToken cancellationToken)
    {
        // 1. İlişkili Users (Kullanıcılar) ile beraber getir.
        var entity = await Query()
            .Include(g => g.Users) 
            .SingleOrDefaultAsync(g => g.Id == request.Id, cancellationToken);
        if (entity is null)
            return Error("Group not found!");

        // 2. İlişki Kontrolü
        if (entity.Users.Any()) 
            return Error("Group can't be deleted because it has relational users!");

        // 3. Silme
        // Generic Delete metodu
        await Delete(entity, cancellationToken);
        return Success("Group deleted successfully.", entity.Id);
    }
}