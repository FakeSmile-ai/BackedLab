using HelloApi.Data;
using HelloApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HelloApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PersonsController(AppDbContext db) : ControllerBase
{
    [HttpGet] public Task<List<Person>> Get() =>
        db.Persons.AsNoTracking().OrderBy(x => x.FullName).ToListAsync();

    [HttpPost] public async Task<ActionResult<Person>> Post(Person p)
    {
        db.Persons.Add(p);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = p.Id }, p);
    }

    [HttpGet("{id:int}")] public async Task<ActionResult<Person>> GetById(int id)
        => await db.Persons.FindAsync(id) is { } p ? Ok(p) : NotFound();
}
