using Microsoft.AspNetCore.Mvc;
using PracticeProject.Entities;
using PracticeProject.Filters;
using PracticeProject.Services;

namespace PracticeProject.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GroupController(IGroupService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] GroupFilter filter)
    {
        var courses = await service.GetGroupsAsync(filter);
        return Ok(courses);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(long id)
    {
        var course = await service.GetGroupAsync(id);
        return Ok(course);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] Group course)
    {
        var added = await service.AddGroupAsync(course);
        return CreatedAtAction(nameof(GetById), new { id = added.Id }, added);
    }

    [HttpPut]
    public async Task<IActionResult> Put([FromBody] Group course)
    {
        var updated = await service.UpdateGroupAsync(course);
        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(long id)
    {
        await service.DeleteGroupAsync(id);
        return NoContent();
    }
}