using CORE.APP.Model.Authentication;
using CORE.APP.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Users.APP.Domain;

namespace Users.APP.Features.Tokens;


public class RefreshTokenRequest : RefreshTokenRequestBase, IRequest<TokenResponse>
{
}
public class RefreshTokenHandler: Service<User>, IRequestHandler<RefreshTokenRequest, TokenResponse>
{
    private readonly ITokenAuthService _tokenAuthService;
    
    public RefreshTokenHandler(DbContext db, ITokenAuthService tokenAuthService) : base(db)
    {
        _tokenAuthService = tokenAuthService;
    }

    protected override IQueryable<User> Query(bool isNoTracking = true)
    {
        // u: User entity delegate, ur: UserRole entity delegate
        return base.Query(isNoTracking).Include(u => u.UserRoles).ThenInclude(ur => ur.Role);
    }
    
    public async Task<TokenResponse> Handle(RefreshTokenRequest request, CancellationToken cancellationToken)
    {
        // Extract the user's claims from request's expired token and security key
        var claims = _tokenAuthService.GetClaims(request.Token, request.SecurityKey);

        // Extract the user ID from claims
        var userId = Convert.ToInt32(claims.SingleOrDefault(claim => claim.Type == "Id").Value);

        // Find user in the Users Table that matches the ID and has a non expired refresh token
        // isNoTracking is false for being tracked by EF Core to update the entity
        var user = await Query(false).SingleOrDefaultAsync(user => user.Id == userId && user.RefreshToken == request.RefreshToken 
            && user.RefreshTokenExpiration >= DateTime.Now, cancellationToken);

        // If user is not found, return null
        if (user is null)
            return null;

        // Generate a new refresh token (for added security)
        user.RefreshToken = _tokenAuthService.GetRefreshToken();

        // Optional: Enable sliding expiration for the refresh token
        // user.RefreshTokenExpiration = DateTime.Now.AddDays(7);

        // Save the updated user state to the database
        await Update(user, cancellationToken);

        // return a token response according to the expiration including the JWT and refresh token.
        var expiration = DateTime.Now.AddMinutes(5);
        return _tokenAuthService.GetTokenResponse(user.Id, user.UserName, user.UserRoles.Select(ur => ur.Role.Name).ToArray(), 
            expiration, request.SecurityKey, request.Issuer, request.Audience, user.RefreshToken);
    }
}