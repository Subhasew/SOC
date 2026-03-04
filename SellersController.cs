using CozyComfort.Api.Data;
using CozyComfort.Api.DTOs;
using CozyComfort.Api.Models;
using CozyComfort.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CozyComfort.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SellersController : ControllerBase
{
    private readonly AppDbContext _db;

    public SellersController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<SellerDto>>> GetAll(CancellationToken ct)
    {
        var items = await _db.Sellers.AsNoTracking().ToListAsync(ct);
        return Ok(items.Select(i => i.ToDto()));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<SellerDto>> GetById(int id, CancellationToken ct)
    {
        var item = await _db.Sellers.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
        if (item is null) return NotFound();
        return Ok(item.ToDto());
    }

    [HttpPost]
    public async Task<ActionResult<SellerDto>> Create(SellerDto dto, CancellationToken ct)
    {
        var entity = new Seller
        {
            Name = dto.Name,
            DistributorId = dto.DistributorId,
            ContactEmail = dto.ContactEmail,
            ContactPhone = dto.ContactPhone
        };

        _db.Sellers.Add(entity);
        await _db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, entity.ToDto());
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<SellerDto>> Update(int id, SellerDto dto, CancellationToken ct)
    {
        var entity = await _db.Sellers.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        entity.Name = dto.Name;
        entity.DistributorId = dto.DistributorId;
        entity.ContactEmail = dto.ContactEmail;
        entity.ContactPhone = dto.ContactPhone;

        await _db.SaveChangesAsync(ct);
        return Ok(entity.ToDto());
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var entity = await _db.Sellers.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        _db.Sellers.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}
