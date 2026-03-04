using CozyComfort.Api.Data;
using CozyComfort.Api.DTOs;
using CozyComfort.Api.Models;
using CozyComfort.Api.Services;
using CozyComfort.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CozyComfort.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly OrderService _orderService;

    public OrdersController(AppDbContext db, OrderService orderService)
    {
        _db = db;
        _orderService = orderService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CustomerOrderDto>>> GetAll(CancellationToken ct)
    {
        var items = await _db.CustomerOrders.AsNoTracking().ToListAsync(ct);
        return Ok(items.Select(i => i.ToDto()));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CustomerOrderDto>> GetById(int id, CancellationToken ct)
    {
        var item = await _db.CustomerOrders.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
        if (item is null) return NotFound();
        return Ok(item.ToDto());
    }

    [HttpPost]
    public async Task<ActionResult<CustomerOrderDto>> Create(CustomerOrderDto dto, CancellationToken ct)
    {
        var entity = new CustomerOrder
        {
            SellerId = dto.SellerId,
            BlanketModelId = dto.BlanketModelId,
            Quantity = dto.Quantity,
            Status = dto.Status,
            CreatedAtUtc = dto.CreatedAtUtc
        };

        _db.CustomerOrders.Add(entity);
        await _db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, entity.ToDto());
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<CustomerOrderDto>> Update(int id, CustomerOrderDto dto, CancellationToken ct)
    {
        var entity = await _db.CustomerOrders.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        entity.SellerId = dto.SellerId;
        entity.BlanketModelId = dto.BlanketModelId;
        entity.Quantity = dto.Quantity;
        entity.Status = dto.Status;
        entity.CreatedAtUtc = dto.CreatedAtUtc;

        await _db.SaveChangesAsync(ct);
        return Ok(entity.ToDto());
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var entity = await _db.CustomerOrders.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        _db.CustomerOrders.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpPost("place")]
    public async Task<ActionResult<PlaceOrderResultDto>> Place(PlaceOrderRequestDto request, CancellationToken ct)
    {
        if (request.Quantity <= 0)
        {
            return BadRequest("Quantity must be greater than zero.");
        }

        var result = await _orderService.PlaceOrderAsync(request, ct);
        return Ok(result);
    }
}
