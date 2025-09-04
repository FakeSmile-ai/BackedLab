using HelloApi.Data;
using HelloApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HelloApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController(AppDbContext db) : ControllerBase
{
    public record OrderCreateDetailDto(int ItemId, int Quantity);
    public record OrderCreateDto(int PersonId, List<OrderCreateDetailDto> Details);

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var orders = await db.Orders
            .Include(o => o.Person)
            .Include(o => o.Details).ThenInclude(d => d.Item)
            .OrderByDescending(o => o.Id)
            .ToListAsync();

        var result = orders.Select(o => new {
            o.Id,
            PersonName = o.Person.FullName,
            o.CreatedAt,
            o.Total,
            Details = o.Details.Select(d => new {
                d.ItemId,
                ItemName = d.Item.Name,
                d.Quantity,
                d.Price,
                d.LineTotal
            })
        });

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] OrderCreateDto dto)
    {
        var person = await db.Persons.FindAsync(dto.PersonId);
        if (person is null) return BadRequest("Person not found.");

        var itemIds = dto.Details.Select(d => d.ItemId).Distinct().ToList();
        var items = await db.Items.Where(i => itemIds.Contains(i.Id)).ToListAsync();
        if (items.Count != itemIds.Count) return BadRequest("Some items not found.");

        var order = new Order { PersonId = dto.PersonId };
        foreach (var d in dto.Details)
        {
            var item = items.First(i => i.Id == d.ItemId);
            var price = item.Price;
            var line = new OrderDetail {
                ItemId = item.Id,
                Quantity = d.Quantity,
                Price = price,
                LineTotal = price * d.Quantity
            };
            order.Details.Add(line);
            order.Total += line.LineTotal;
        }

        db.Orders.Add(order);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(Get), new { id = order.Id }, new { order.Id, order.Total });
    }
}
