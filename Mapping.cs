using CozyComfort.Api.Models;
using CozyComfort.Shared.DTOs;

namespace CozyComfort.Api.DTOs;

public static class Mapping
{
    public static BlanketModelDto ToDto(this BlanketModel entity) =>
        new()
        {
            Id = entity.Id,
            Name = entity.Name,
            Material = entity.Material,
            Size = entity.Size,
            Color = entity.Color,
            Price = entity.Price
        };

    public static DistributorDto ToDto(this Distributor entity) =>
        new()
        {
            Id = entity.Id,
            Name = entity.Name,
            ContactEmail = entity.ContactEmail,
            ContactPhone = entity.ContactPhone
        };

    public static SellerDto ToDto(this Seller entity) =>
        new()
        {
            Id = entity.Id,
            Name = entity.Name,
            DistributorId = entity.DistributorId,
            ContactEmail = entity.ContactEmail,
            ContactPhone = entity.ContactPhone
        };

    public static ManufacturerInventoryDto ToDto(this ManufacturerInventory entity) =>
        new()
        {
            Id = entity.Id,
            BlanketModelId = entity.BlanketModelId,
            Quantity = entity.Quantity,
            ProductionCapacityPerDay = entity.ProductionCapacityPerDay,
            LeadTimeDays = entity.LeadTimeDays
        };

    public static DistributorInventoryDto ToDto(this DistributorInventory entity) =>
        new()
        {
            Id = entity.Id,
            DistributorId = entity.DistributorId,
            BlanketModelId = entity.BlanketModelId,
            Quantity = entity.Quantity
        };

    public static SellerInventoryDto ToDto(this SellerInventory entity) =>
        new()
        {
            Id = entity.Id,
            SellerId = entity.SellerId,
            BlanketModelId = entity.BlanketModelId,
            Quantity = entity.Quantity
        };

    public static CustomerOrderDto ToDto(this CustomerOrder entity) =>
        new()
        {
            Id = entity.Id,
            SellerId = entity.SellerId,
            BlanketModelId = entity.BlanketModelId,
            Quantity = entity.Quantity,
            Status = entity.Status,
            CreatedAtUtc = entity.CreatedAtUtc
        };
}
