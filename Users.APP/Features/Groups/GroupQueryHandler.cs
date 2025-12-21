using CORE.APP.Model;
using CORE.APP.Services;
using MediatR;
using Users.APP.Domain;

namespace Users.APP.Features.Groups;

public class GroupQueryRequest : Request, IRequest<IQueryable<GroupQueryResponse>>
{
}

public class GroupQueryResponse : Response
{
    public string Title { get; set; }
}


public class GroupQueryHandler: Service<Group>, IRequestHandler<GroupQueryRequest, IQueryable<GroupQueryResponse>>
{
    public GroupQueryHandler(UsersDb db) : base(db)
    {
        
    }
    
    public Task<IQueryable<GroupQueryResponse>> Handle(GroupQueryRequest request, CancellationToken cancellationToken)
    {
        // Service<Group> üzerinden Query() çağırıyoruz.
        var query = Query().Select(g => new GroupQueryResponse
        {
            Id = g.Id,
            Guid = g.Guid, // Guid string ise direkt ata, değilse .ToString()
            Title = g.Title
        });

        // İstersen sıralama ekleyebilirsin
        query = query.OrderBy(g => g.Title);

        return Task.FromResult(query);
    }
}