using System.Security.Claims;
using GymBookingAPI.Dtos;
using GymBookingAPI.Mappings;
using GymBookingAPI.Models;
using GymBookingAPI.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymBookingAPI.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class BookingsController(IBookingRepository repo, IMemberRepository members) : ControllerBase
{
    /// <summary>Gets all bookings (admin only).</summary>
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IEnumerable<BookingDto>>> GetAll()
    {
        var bookings = await repo.GetAllAsync();
        return Ok(bookings.Select(b => b.ToDto()));
    }

    /// <summary>Gets one booking (owner or admin).</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookingDto>> GetById(int id)
    {
        var booking = await repo.GetByIdAsync(id);
        if (booking is null) return NotFound();
        if (!await IsOwnerOrAdminAsync(booking.MemberId)) return Forbid();

        return Ok(booking.ToDto());
    }

    /// <summary>Books a member into a class (users can only book themselves).</summary>
    [HttpPost]
    public async Task<ActionResult<BookingDto>> Create(CreateBookingDto dto)
    {
        if (!await IsOwnerOrAdminAsync(dto.MemberId)) return Forbid();

        var gymClass = await repo.GetClassWithBookingsAsync(dto.GymClassId);
        if (gymClass is null)
            return NotFound($"Class {dto.GymClassId} does not exist.");

        if (!await repo.MemberExistsAsync(dto.MemberId))
            return BadRequest($"Member {dto.MemberId} does not exist.");

        if (await repo.AlreadyBookedAsync(dto.MemberId, dto.GymClassId))
            return Conflict("Member has already booked this class.");

        if (gymClass.Bookings.Count >= gymClass.Capacity)
            return Conflict("This class is full.");

        var booking = new Booking
        {
            MemberId = dto.MemberId,
            GymClassId = dto.GymClassId,
            BookedAt = DateTime.UtcNow
        };
        await repo.AddAsync(booking);

        var created = await repo.GetByIdAsync(booking.Id);
        return CreatedAtAction(nameof(GetById), new { id = booking.Id }, created!.ToDto());
    }

    /// <summary>Moves a booking to a different class (owner or admin).</summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateBookingDto dto)
    {
        var booking = await repo.GetByIdAsync(id);
        if (booking is null) return NotFound();
        if (!await IsOwnerOrAdminAsync(booking.MemberId)) return Forbid();

        var newClass = await repo.GetClassWithBookingsAsync(dto.GymClassId);
        if (newClass is null)
            return NotFound($"Class {dto.GymClassId} does not exist.");

        if (await repo.AlreadyBookedAsync(booking.MemberId, dto.GymClassId, excludeBookingId: id))
            return Conflict("Member has already booked this class.");

        if (dto.GymClassId != booking.GymClassId && newClass.Bookings.Count >= newClass.Capacity)
            return Conflict("This class is full.");

        booking.GymClassId = dto.GymClassId;
        await repo.UpdateAsync(booking);
        return NoContent();
    }

    /// <summary>Cancels a booking (owner or admin).</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var booking = await repo.GetByIdAsync(id);
        if (booking is null) return NotFound();
        if (!await IsOwnerOrAdminAsync(booking.MemberId)) return Forbid();

        await repo.DeleteAsync(booking);
        return NoContent();
    }

    // Admins can act on any booking; users only on bookings for their own member record
    private async Task<bool> IsOwnerOrAdminAsync(int memberId)
    {
        if (User.IsInRole("Admin")) return true;

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null) return false;

        var member = await members.GetByUserIdAsync(userId);
        return member?.Id == memberId;
    }
}