using Microsoft.AspNetCore.Mvc;
using PracticeProject.Entities;
using PracticeProject.Filters;
using PracticeProject.Services;

namespace PracticeProject.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ParticipantController(IParticipantService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] ParticipantFilter filter)
    {
        var courses = await service.GetParticipantsAsync(filter);
        return Ok(courses);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(long id)
    {
        var course = await service.GetParticipantAsync(id);
        return Ok(course);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] Participant course)
    {
        var added = await service.AddParticipantAsync(course);
        return CreatedAtAction(nameof(GetById), new { id = added.Id }, added);
    }

    [HttpPut]
    public async Task<IActionResult> Put([FromBody] Participant course)
    {
        var updated = await service.UpdateParticipantAsync(course);
        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(long id)
    {
        await service.DeleteParticipantAsync(id);
        return NoContent();
    }
}