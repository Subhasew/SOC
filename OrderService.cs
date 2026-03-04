using CozyComfort.Api.Data;
using CozyComfort.Api.Models;
using CozyComfort.Shared.DTOs;
using Microsoft.EntityFrameworkCore;

namespace CozyComfort.Api.Services;

public class OrderService
{
    private readonly AppDbContext _db;

    public OrderService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<PlaceOrderResultDto> PlaceOrderAsync(PlaceOrderRequestDto request, CancellationToken ct = default)
    {
        var seller = await _db.Sellers.FirstOrDefaultAsync(s => s.Id == request.SellerId, ct);
        if (seller is null)
        {
            return new PlaceOrderResultDto
            {
                OrderId = 0,
                Status = OrderStatus.Backordered,
                Message = "Seller not found."
            };
        }

        var order = new CustomerOrder
        {
            SellerId = request.SellerId,
            BlanketModelId = request.BlanketModelId,
            Quantity = request.Quantity,
            Status = OrderStatus.Created,
            CreatedAtUtc = DateTime.UtcNow
        };

        // Try seller inventory first
        var sellerStock = await _db.SellerInventories.FirstOrDefaultAsync(
            s => s.SellerId == request.SellerId && s.BlanketModelId == request.BlanketModelId, ct);

        if (sellerStock is not null && sellerStock.Quantity >= request.Quantity)
        {
            sellerStock.Quantity -= request.Quantity;
            order.Status = OrderStatus.FulfilledFromSellerStock;
            _db.CustomerOrders.Add(order);
            await _db.SaveChangesAsync(ct);
            return new PlaceOrderResultDto
            {
                OrderId = order.Id,
                Status = order.Status,
                Message = "Fulfilled from seller stock."
            };
        }

        // Try distributor inventory
        var distributorStock = await _db.DistributorInventories.FirstOrDefaultAsync(
            d => d.DistributorId == seller.DistributorId && d.BlanketModelId == request.BlanketModelId, ct);

        if (distributorStock is not null && distributorStock.Quantity >= request.Quantity)
        {
            distributorStock.Quantity -= request.Quantity;
            order.Status = OrderStatus.FulfilledFromDistributorStock;
            _db.CustomerOrders.Add(order);
            await _db.SaveChangesAsync(ct);
            return new PlaceOrderResultDto
            {
                OrderId = order.Id,
                Status = order.Status,
                Message = "Fulfilled from distributor stock."
            };
        }

        // Check manufacturer capacity/stock
        var manufacturerStock = await _db.ManufacturerInventories.FirstOrDefaultAsync(
            m => m.BlanketModelId == request.BlanketModelId, ct);

        if (manufacturerStock is not null && manufacturerStock.Quantity >= request.Quantity)
        {
            manufacturerStock.Quantity -= request.Quantity;
            order.Status = OrderStatus.ProductionRequested;
            _db.CustomerOrders.Add(order);
            await _db.SaveChangesAsync(ct);
            return new PlaceOrderResultDto
            {
                OrderId = order.Id,
                Status = order.Status,
                Message = $"Production requested. Estimated lead time: {manufacturerStock.LeadTimeDays} days."
            };
        }

        order.Status = OrderStatus.Backordered;
        _db.CustomerOrders.Add(order);
        await _db.SaveChangesAsync(ct);
        return new PlaceOrderResultDto
        {
            OrderId = order.Id,
            Status = order.Status,
            Message = "Backordered: insufficient stock."
        };
    }
}
