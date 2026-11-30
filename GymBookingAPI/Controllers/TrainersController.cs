using GymBookingAPI.Dtos;
using GymBookingAPI.Mappings;
using GymBookingAPI.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace GymBookingAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TrainersController(ITrainerRepository repo) : ControllerBase
{
    // GET api/trainers
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TrainerDto>>> GetAll()
    {
        var trainers = await repo.GetAllAsync();
        return Ok(trainers.Select(t => t.ToDto()));
    }

    // GET api/trainers/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<TrainerDto>> GetById(int id)
    {
        var trainer = await repo.GetByIdAsync(id);
        return trainer is null ? NotFound() : Ok(trainer.ToDto());
    }

    // POST api/trainers
    [HttpPost]
    public async Task<ActionResult<TrainerDto>> Create(CreateTrainerDto dto)
    {
        if (await repo.EmailExistsAsync(dto.Email))
            return Conflict($"A trainer with email {dto.Email} already exists.");

        var trainer = dto.ToEntity();
        await repo.AddAsync(trainer);
        return CreatedAtAction(nameof(GetById), new { id = trainer.Id }, trainer.ToDto());
    }

    // PUT api/trainers/5
    [HttpPut("{id:int}")]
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

    // DELETE api/trainers/5
    [HttpDelete("{id:int}")]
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