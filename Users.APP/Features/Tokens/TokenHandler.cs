using CORE.APP.Model.Authentication;
using CORE.APP.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Users.APP.Domain;

namespace Users.APP.Features.Tokens;



public class TokenRequest : TokenRequestBase, IRequest<TokenResponse>
{
}

public class TokenHandler: Service<User>, IRequestHandler<TokenRequest, TokenResponse>
{
    private readonly ITokenAuthService _tokenAuthService; 
    
    public TokenHandler(DbContext db, ITokenAuthService tokenAuthService) : base(db)
    {
        _tokenAuthService = tokenAuthService;
    }
    
    protected override IQueryable<User> Query(bool isNoTracking = true)
    {
        // u: User entity delegate, ur: UserRole entity delegate
        return base.Query(isNoTracking).Include(u => u.UserRoles).ThenInclude(ur => ur.Role);
    }
    
    public async Task<TokenResponse> Handle(TokenRequest request, CancellationToken cancellationToken)
    {
        // Attempt to retrieve the active user by user name and password
        // isNoTracking is false for being tracked by EF Core to update the entity
        var user = await Query(false).SingleOrDefaultAsync(u => u.UserName == request.UserName && u.Password == request.Password 
            && u.IsActive, cancellationToken);

        // If user not found, return null
        if (user is null)
            return null;

        // Generate refresh token and save it to the Users table for the retrieved user with expiration date and time
        user.RefreshToken = _tokenAuthService.GetRefreshToken();
        user.RefreshTokenExpiration = DateTime.Now.AddDays(7); // the refresh token will expire after 7 days from DateTime.Now's execution value
        await Update(user, cancellationToken);

        // return a token response according to the expiration including the JWT and refresh token.
        var expiration = DateTime.Now.AddMinutes(5); // the JWT will expire after 5 minutes from DateTime.Now's execution value
        return _tokenAuthService.GetTokenResponse(user.Id, user.UserName, user.UserRoles.Select(ur => ur.Role.Name).ToArray(), 
            expiration, request.SecurityKey, request.Issuer, request.Audience, user.RefreshToken);
    }
}