using GymBookingAPI.Dtos;
using GymBookingAPI.Mappings;
using GymBookingAPI.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymBookingAPI.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class TrainersController(ITrainerRepository repo) : ControllerBase
{
    /// <summary>Gets all trainers.</summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TrainerDto>>> GetAll()
    {
        var trainers = await repo.GetAllAsync();
        return Ok(trainers.Select(t => t.ToDto()));
    }

    /// <summary>Gets one trainer by id.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<TrainerDto>> GetById(int id)
    {
        var trainer = await repo.GetByIdAsync(id);
        return trainer is null ? NotFound() : Ok(trainer.ToDto());
    }

    /// <summary>Creates a trainer (admin only).</summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<TrainerDto>> Create(CreateTrainerDto dto)
    {
        if (await repo.EmailExistsAsync(dto.Email))
            return Conflict($"A trainer with email {dto.Email} already exists.");

        var trainer = dto.ToEntity();
        await repo.AddAsync(trainer);
        return CreatedAtAction(nameof(GetById), new { id = trainer.Id }, trainer.ToDto());
    }

    /// <summary>Updates a trainer (admin only).</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, UpdateTrainerDto dto)
    {
        var trainer = await repo.GetByIdAsync(id);
        if (trainer is null) return NotFound();

        if (await repo.EmailExistsAsync(dto.Email, excludeId: id))
            return Conflict($"A trainer with email {dto.Email} already exists.");

        dto.ApplyTo(trainer);
        await repo.UpdateAsync(trainer);
        return NoContent();
    }

    /// <summary>Deletes a trainer with no classes (admin only).</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var trainer = await repo.GetByIdAsync(id);
        if (trainer is null) return NotFound();

        if (await repo.HasClassesAsync(id))
            return Conflict("Cannot delete a trainer who still has classes.");

        await repo.DeleteAsync(trainer);
        return NoContent();
    }
}