using Api.Data;
using Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers;

public record FloristInput(string Name, string Phone, string? Email, string Address);

[ApiController]
[Route("api/florists")]
public class FloristsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await db.Florists.OrderBy(f => f.Name).ToListAsync());

    [HttpPost]
    public async Task<IActionResult> Create(FloristInput input)
    {
        var florist = new Florist { Name = input.Name, Phone = input.Phone, Email = input.Email, Address = input.Address };
        db.Florists.Add(florist);
        await db.SaveChangesAsync();
        return Ok(florist);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, FloristInput input)
    {
        var florist = await db.Florists.FindAsync(id);
        if (florist is null) return NotFound();

        (florist.Name, florist.Phone, florist.Email, florist.Address) =
            (input.Name, input.Phone, input.Email, input.Address);
        await db.SaveChangesAsync();
        return Ok(florist);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var florist = await db.Florists.FindAsync(id);
        if (florist is null) return NotFound();

        if (await db.Orders.AnyAsync(o => o.FloristId == id))
            return Conflict("לא ניתן למחוק שוזרת שיש לה הזמנות");

        db.Florists.Remove(florist);
        await db.SaveChangesAsync();
        return NoContent();
    }
}