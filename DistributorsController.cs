using CozyComfort.Api.Data;
using CozyComfort.Api.DTOs;
using CozyComfort.Api.Models;
using CozyComfort.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CozyComfort.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DistributorsController : ControllerBase
{
    private readonly AppDbContext _db;

    public DistributorsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<DistributorDto>>> GetAll(CancellationToken ct)
    {
        var items = await _db.Distributors.AsNoTracking().ToListAsync(ct);
        return Ok(items.Select(i => i.ToDto()));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DistributorDto>> GetById(int id, CancellationToken ct)
    {
        var item = await _db.Distributors.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
        if (item is null) return NotFound();
        return Ok(item.ToDto());
    }

    [HttpPost]
    public async Task<ActionResult<DistributorDto>> Create(DistributorDto dto, CancellationToken ct)
    {
        var entity = new Distributor
        {
            Name = dto.Name,
            ContactEmail = dto.ContactEmail,
            ContactPhone = dto.ContactPhone
        };

        _db.Distributors.Add(entity);
        await _db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, entity.ToDto());
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<DistributorDto>> Update(int id, DistributorDto dto, CancellationToken ct)
    {
        var entity = await _db.Distributors.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        entity.Name = dto.Name;
        entity.ContactEmail = dto.ContactEmail;
        entity.ContactPhone = dto.ContactPhone;

        await _db.SaveChangesAsync(ct);
        return Ok(entity.ToDto());
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var entity = await _db.Distributors.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        _db.Distributors.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}
