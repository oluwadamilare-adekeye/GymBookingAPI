using Microsoft.AspNetCore.Identity;

namespace GymBookingAPI.Services;

public interface ITokenService
{
    (string Token, DateTime ExpiresAt) CreateToken(IdentityUser user, IList<string> roles);
}