using System.ComponentModel.DataAnnotations;
using CORE.APP.Model;
using CORE.APP.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Users.APP.Domain;

namespace Users.APP.Features.Groups;


public class GroupCreateRequest : Request, IRequest<CommandResponse>
{
    
    [Required, StringLength(100)]
    public string Title { get; set; }
}

public class GroupCreateHandler: Service<Group>, IRequestHandler<GroupCreateRequest, CommandResponse>
{
    public GroupCreateHandler(UsersDb db) : base(db)
    {
        
    }
    
    
        public async Task<CommandResponse> Handle(GroupCreateRequest request, CancellationToken cancellationToken)
        {
            
            if (await Query().AnyAsync(g => g.Title == request.Title.Trim(), cancellationToken))
                return Error("Group with the same title exists!");
            var entity = new Group
            {
                Title = request.Title.Trim()
                // Guid ataması Service<T>.Create içinde var.
            };
            await Create(entity, cancellationToken);
            return Success("Group created successfully.", entity.Id);
        }
}