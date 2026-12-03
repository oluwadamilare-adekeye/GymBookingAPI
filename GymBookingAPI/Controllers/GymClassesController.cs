using GymBookingAPI.Dtos;
using GymBookingAPI.Mappings;
using GymBookingAPI.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace GymBookingAPI.Controllers;

[ApiController]
[Route("api/classes")]
public class GymClassesController(IGymClassRepository repo) : ControllerBase
{
    /// <summary>Gets classes, with optional filtering (trainer, date range, title search) and pagination.</summary>
    [HttpGet]
    public async Task<ActionResult<PagedResult<GymClassDto>>> GetAll([FromQuery] GymClassQuery query)
    {
        var (items, total) = await repo.GetPagedAsync(query);
        var totalPages = (int)Math.Ceiling(total / (double)query.PageSize);

        return Ok(new PagedResult<GymClassDto>(
            items.Select(c => c.ToDto()), query.Page, query.PageSize, total, totalPages));
    }

    /// <summary>Gets one class by id.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<GymClassDto>> GetById(int id)
    {
        var gymClass = await repo.GetByIdAsync(id);
        return gymClass is null ? NotFound() : Ok(gymClass.ToDto());
    }

    /// <summary>Creates a class for an existing trainer.</summary>
    [HttpPost]
    public async Task<ActionResult<GymClassDto>> Create(CreateGymClassDto dto)
    {
        if (!await repo.TrainerExistsAsync(dto.TrainerId))
            return BadRequest($"Trainer {dto.TrainerId} does not exist.");

        var gymClass = dto.ToEntity();
        await repo.AddAsync(gymClass);

        // Reload so the response includes the trainer's name
        var created = await repo.GetByIdAsync(gymClass.Id);
        return CreatedAtAction(nameof(GetById), new { id = gymClass.Id }, created!.ToDto());
    }

    /// <summary>Updates a class.</summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateGymClassDto dto)
    {
        var gymClass = await repo.GetByIdAsync(id);
        if (gymClass is null) return NotFound();

        if (!await repo.TrainerExistsAsync(dto.TrainerId))
            return BadRequest($"Trainer {dto.TrainerId} does not exist.");

        // Can't shrink a class below the number already booked
        if (dto.Capacity < gymClass.Bookings.Count)
            return Conflict("Capacity cannot be lower than the number of existing bookings.");

        dto.ApplyTo(gymClass);
        await repo.UpdateAsync(gymClass);
        return NoContent();
    }

    /// <summary>Deletes a class (its bookings are cascade-deleted).</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var gymClass = await repo.GetByIdAsync(id);
        if (gymClass is null) return NotFound();

        await repo.DeleteAsync(gymClass);
        return NoContent();
    }
}