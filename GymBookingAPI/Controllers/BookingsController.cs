using GymBookingAPI.Dtos;
using GymBookingAPI.Mappings;
using GymBookingAPI.Models;
using GymBookingAPI.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace GymBookingAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingsController(IBookingRepository repo) : ControllerBase
{
    /// <summary>Gets all bookings.</summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookingDto>>> GetAll()
    {
        var bookings = await repo.GetAllAsync();
        return Ok(bookings.Select(b => b.ToDto()));
    }

    /// <summary>Gets one booking by id.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookingDto>> GetById(int id)
    {
        var booking = await repo.GetByIdAsync(id);
        return booking is null ? NotFound() : Ok(booking.ToDto());
    }

    /// <summary>Books a member into a class.</summary>
    [HttpPost]
    public async Task<ActionResult<BookingDto>> Create(CreateBookingDto dto)
    {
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

        // Reload so the response includes member and class details
        var created = await repo.GetByIdAsync(booking.Id);
        return CreatedAtAction(nameof(GetById), new { id = booking.Id }, created!.ToDto());
    }

    /// <summary>Moves a booking to a different class.</summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateBookingDto dto)
    {
        var booking = await repo.GetByIdAsync(id);
        if (booking is null) return NotFound();

        var newClass = await repo.GetClassWithBookingsAsync(dto.GymClassId);
        if (newClass is null)
            return NotFound($"Class {dto.GymClassId} does not exist.");

        if (await repo.AlreadyBookedAsync(booking.MemberId, dto.GymClassId, excludeBookingId: id))
            return Conflict("Member has already booked this class.");

        // Only check capacity when moving to a different class
        if (dto.GymClassId != booking.GymClassId && newClass.Bookings.Count >= newClass.Capacity)
            return Conflict("This class is full.");

        booking.GymClassId = dto.GymClassId;
        await repo.UpdateAsync(booking);
        return NoContent();
    }

    /// <summary>Cancels a booking.</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var booking = await repo.GetByIdAsync(id);
        if (booking is null) return NotFound();

        await repo.DeleteAsync(booking);
        return NoContent();
    }
}