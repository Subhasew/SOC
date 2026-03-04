using CozyComfort.Api.Data;
using CozyComfort.Api.DTOs;
using CozyComfort.Api.Models;
using CozyComfort.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CozyComfort.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SellerInventoriesController : ControllerBase
{
    private readonly AppDbContext _db;

    public SellerInventoriesController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<SellerInventoryDto>>> GetAll(CancellationToken ct)
    {
        var items = await _db.SellerInventories.AsNoTracking().ToListAsync(ct);
        return Ok(items.Select(i => i.ToDto()));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<SellerInventoryDto>> GetById(int id, CancellationToken ct)
    {
        var item = await _db.SellerInventories.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
        if (item is null) return NotFound();
        return Ok(item.ToDto());
    }

    [HttpPost]
    public async Task<ActionResult<SellerInventoryDto>> Create(SellerInventoryDto dto, CancellationToken ct)
    {
        var entity = new SellerInventory
        {
            SellerId = dto.SellerId,
            BlanketModelId = dto.BlanketModelId,
            Quantity = dto.Quantity
        };

        _db.SellerInventories.Add(entity);
        await _db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, entity.ToDto());
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<SellerInventoryDto>> Update(int id, SellerInventoryDto dto, CancellationToken ct)
    {
        var entity = await _db.SellerInventories.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        entity.SellerId = dto.SellerId;
        entity.BlanketModelId = dto.BlanketModelId;
        entity.Quantity = dto.Quantity;

        await _db.SaveChangesAsync(ct);
        return Ok(entity.ToDto());
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var entity = await _db.SellerInventories.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        _db.SellerInventories.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}
