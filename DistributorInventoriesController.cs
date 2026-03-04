using CozyComfort.Api.Data;
using CozyComfort.Api.DTOs;
using CozyComfort.Api.Models;
using CozyComfort.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CozyComfort.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DistributorInventoriesController : ControllerBase
{
    private readonly AppDbContext _db;

    public DistributorInventoriesController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<DistributorInventoryDto>>> GetAll(CancellationToken ct)
    {
        var items = await _db.DistributorInventories.AsNoTracking().ToListAsync(ct);
        return Ok(items.Select(i => i.ToDto()));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DistributorInventoryDto>> GetById(int id, CancellationToken ct)
    {
        var item = await _db.DistributorInventories.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
        if (item is null) return NotFound();
        return Ok(item.ToDto());
    }

    [HttpPost]
    public async Task<ActionResult<DistributorInventoryDto>> Create(DistributorInventoryDto dto, CancellationToken ct)
    {
        var entity = new DistributorInventory
        {
            DistributorId = dto.DistributorId,
            BlanketModelId = dto.BlanketModelId,
            Quantity = dto.Quantity
        };

        _db.DistributorInventories.Add(entity);
        await _db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, entity.ToDto());
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<DistributorInventoryDto>> Update(int id, DistributorInventoryDto dto, CancellationToken ct)
    {
        var entity = await _db.DistributorInventories.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        entity.DistributorId = dto.DistributorId;
        entity.BlanketModelId = dto.BlanketModelId;
        entity.Quantity = dto.Quantity;

        await _db.SaveChangesAsync(ct);
        return Ok(entity.ToDto());
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var entity = await _db.DistributorInventories.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        _db.DistributorInventories.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}
