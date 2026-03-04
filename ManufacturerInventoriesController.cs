using CozyComfort.Api.Data;
using CozyComfort.Api.DTOs;
using CozyComfort.Api.Models;
using CozyComfort.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CozyComfort.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ManufacturerInventoriesController : ControllerBase
{
    private readonly AppDbContext _db;

    public ManufacturerInventoriesController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ManufacturerInventoryDto>>> GetAll(CancellationToken ct)
    {
        var items = await _db.ManufacturerInventories.AsNoTracking().ToListAsync(ct);
        return Ok(items.Select(i => i.ToDto()));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ManufacturerInventoryDto>> GetById(int id, CancellationToken ct)
    {
        var item = await _db.ManufacturerInventories.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
        if (item is null) return NotFound();
        return Ok(item.ToDto());
    }

    [HttpPost]
    public async Task<ActionResult<ManufacturerInventoryDto>> Create(ManufacturerInventoryDto dto, CancellationToken ct)
    {
        var entity = new ManufacturerInventory
        {
            BlanketModelId = dto.BlanketModelId,
            Quantity = dto.Quantity,
            ProductionCapacityPerDay = dto.ProductionCapacityPerDay,
            LeadTimeDays = dto.LeadTimeDays
        };

        _db.ManufacturerInventories.Add(entity);
        await _db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, entity.ToDto());
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ManufacturerInventoryDto>> Update(int id, ManufacturerInventoryDto dto, CancellationToken ct)
    {
        var entity = await _db.ManufacturerInventories.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        entity.BlanketModelId = dto.BlanketModelId;
        entity.Quantity = dto.Quantity;
        entity.ProductionCapacityPerDay = dto.ProductionCapacityPerDay;
        entity.LeadTimeDays = dto.LeadTimeDays;

        await _db.SaveChangesAsync(ct);
        return Ok(entity.ToDto());
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var entity = await _db.ManufacturerInventories.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        _db.ManufacturerInventories.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}
