using CozyComfort.Api.Data;
using CozyComfort.Api.DTOs;
using CozyComfort.Api.Models;
using CozyComfort.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CozyComfort.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BlanketModelsController : ControllerBase
{
    private readonly AppDbContext _db;

    public BlanketModelsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BlanketModelDto>>> GetAll(CancellationToken ct)
    {
        var items = await _db.BlanketModels.AsNoTracking().ToListAsync(ct);
        return Ok(items.Select(i => i.ToDto()));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BlanketModelDto>> GetById(int id, CancellationToken ct)
    {
        var item = await _db.BlanketModels.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
        if (item is null) return NotFound();
        return Ok(item.ToDto());
    }

    [HttpPost]
    public async Task<ActionResult<BlanketModelDto>> Create(BlanketModelDto dto, CancellationToken ct)
    {
        var entity = new BlanketModel
        {
            Name = dto.Name,
            Material = dto.Material,
            Size = dto.Size,
            Color = dto.Color,
            Price = dto.Price
        };

        _db.BlanketModels.Add(entity);
        await _db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, entity.ToDto());
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<BlanketModelDto>> Update(int id, BlanketModelDto dto, CancellationToken ct)
    {
        var entity = await _db.BlanketModels.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        entity.Name = dto.Name;
        entity.Material = dto.Material;
        entity.Size = dto.Size;
        entity.Color = dto.Color;
        entity.Price = dto.Price;

        await _db.SaveChangesAsync(ct);
        return Ok(entity.ToDto());
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var entity = await _db.BlanketModels.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        _db.BlanketModels.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}
