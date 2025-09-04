using HelloApi.Models;
using HelloApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace HelloApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MessagesController(IMessageService svc) : ControllerBase
{
    [HttpGet] public Task<List<Message>> Get() => svc.GetAllAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Message>> GetById(int id)
        => (await svc.GetAsync(id)) is { } m ? Ok(m) : NotFound();

    public record CreateDto(string MessageText);
    [HttpPost]
    public async Task<ActionResult<Message>> Post([FromBody] CreateDto dto)
    {
        var m = await svc.CreateAsync(dto.MessageText);
        return CreatedAtAction(nameof(GetById), new { id = m.Id }, m);
    }

    public record UpdateDto(string MessageText);
    [HttpPut("{id:int}")]
    public async Task<ActionResult<Message>> Put(int id, [FromBody] UpdateDto dto)
        => (await svc.UpdateAsync(id, dto.MessageText)) is { } m ? Ok(m) : NotFound();

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
        => await svc.DeleteAsync(id) ? NoContent() : NotFound();
}
