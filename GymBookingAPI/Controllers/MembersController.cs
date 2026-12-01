using GymBookingAPI.Dtos;
using GymBookingAPI.Mappings;
using GymBookingAPI.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymBookingAPI.Controllers;

[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/[controller]")]
public class MembersController(IMemberRepository repo) : ControllerBase
{
    /// <summary>Gets all members.</summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<MemberDto>>> GetAll()
    {
        var members = await repo.GetAllAsync();
        return Ok(members.Select(m => m.ToDto()));
    }

    /// <summary>Gets one member by id.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<MemberDto>> GetById(int id)
    {
        var member = await repo.GetByIdAsync(id);
        return member is null ? NotFound() : Ok(member.ToDto());
    }

    /// <summary>Creates a member (users register via /api/auth/register).</summary>
    [HttpPost]
    public async Task<ActionResult<MemberDto>> Create(CreateMemberDto dto)
    {
        if (await repo.EmailExistsAsync(dto.Email))
            return Conflict($"A member with email {dto.Email} already exists.");

        var member = dto.ToEntity();
        await repo.AddAsync(member);
        return CreatedAtAction(nameof(GetById), new { id = member.Id }, member.ToDto());
    }

    /// <summary>Updates a member.</summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateMemberDto dto)
    {
        var member = await repo.GetByIdAsync(id);
        if (member is null) return NotFound();

        if (await repo.EmailExistsAsync(dto.Email, excludeId: id))
            return Conflict($"A member with email {dto.Email} already exists.");

        dto.ApplyTo(member);
        await repo.UpdateAsync(member);
        return NoContent();
    }

    /// <summary>Deletes a member (their bookings are cascade-deleted).</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var member = await repo.GetByIdAsync(id);
        if (member is null) return NotFound();

        await repo.DeleteAsync(member);
        return NoContent();
    }
}