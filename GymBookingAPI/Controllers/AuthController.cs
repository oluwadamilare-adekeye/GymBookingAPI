using GymBookingAPI.Dtos;
using GymBookingAPI.Models;
using GymBookingAPI.Repositories;
using GymBookingAPI.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GymBookingAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(
    UserManager<IdentityUser> userManager,
    IMemberRepository members,
    ITokenService tokens) : ControllerBase
{
    /// <summary>Registers a new member account and returns a JWT.</summary>
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register(RegisterDto dto)
    {
        if (await userManager.FindByEmailAsync(dto.Email) is not null || await members.EmailExistsAsync(dto.Email))
            return Conflict($"An account with email {dto.Email} already exists.");

        var user = new IdentityUser { UserName = dto.Email, Email = dto.Email };
        var result = await userManager.CreateAsync(user, dto.Password); // hashes the password
        if (!result.Succeeded)
            return BadRequest(result.Errors.Select(e => e.Description));

        await userManager.AddToRoleAsync(user, "User");

        var member = new Member { Name = dto.Name, Email = dto.Email, JoinDate = DateTime.UtcNow, UserId = user.Id };
        await members.AddAsync(member);

        return Ok(await BuildResponse(user, member.Id));
    }

    /// <summary>Logs in and returns a JWT.</summary>
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto)
    {
        var user = await userManager.FindByEmailAsync(dto.Email);
        if (user is null || !await userManager.CheckPasswordAsync(user, dto.Password))
            return Unauthorized("Invalid email or password.");

        var member = await members.GetByUserIdAsync(user.Id);
        return Ok(await BuildResponse(user, member?.Id));
    }

    private async Task<AuthResponseDto> BuildResponse(IdentityUser user, int? memberId)
    {
        var roles = await userManager.GetRolesAsync(user);
        var (token, expiresAt) = tokens.CreateToken(user, roles);
        return new AuthResponseDto(token, expiresAt, user.Email!, roles, memberId);
    }
}