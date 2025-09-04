using HelloApi.Data;
using HelloApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HelloApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ItemsController(AppDbContext db) : ControllerBase
{
    [HttpGet] public Task<List<Item>> Get() =>
        db.Items.AsNoTracking().OrderBy(x => x.Name).ToListAsync();

    [HttpPost] public async Task<ActionResult<Item>> Post(Item i)
    {
        db.Items.Add(i);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = i.Id }, i);
    }

    [HttpGet("{id:int}")] public async Task<ActionResult<Item>> GetById(int id)
        => await db.Items.FindAsync(id) is { } it ? Ok(it) : NotFound();
}
