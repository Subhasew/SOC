namespace CozyComfort.Shared.DTOs;

public class BlanketModelDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Material { get; set; } = string.Empty;
    public string Size { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public decimal Price { get; set; }
}

public class DistributorDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
}

public class SellerDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int DistributorId { get; set; }
    public string ContactEmail { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
}

public class ManufacturerInventoryDto
{
    public int Id { get; set; }
    public int BlanketModelId { get; set; }
    public int Quantity { get; set; }
    public int ProductionCapacityPerDay { get; set; }
    public int LeadTimeDays { get; set; }
}

public class DistributorInventoryDto
{
    public int Id { get; set; }
    public int DistributorId { get; set; }
    public int BlanketModelId { get; set; }
    public int Quantity { get; set; }
}

public class SellerInventoryDto
{
    public int Id { get; set; }
    public int SellerId { get; set; }
    public int BlanketModelId { get; set; }
    public int Quantity { get; set; }
}

public enum OrderStatus
{
    Created = 0,
    FulfilledFromSellerStock = 1,
    FulfilledFromDistributorStock = 2,
    ProductionRequested = 3,
    Backordered = 4
}

public class CustomerOrderDto
{
    public int Id { get; set; }
    public int SellerId { get; set; }
    public int BlanketModelId { get; set; }
    public int Quantity { get; set; }
    public OrderStatus Status { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

public class PlaceOrderRequestDto
{
    public int SellerId { get; set; }
    public int BlanketModelId { get; set; }
    public int Quantity { get; set; }
}

public class PlaceOrderResultDto
{
    public int OrderId { get; set; }
    public OrderStatus Status { get; set; }
    public string Message { get; set; } = string.Empty;
}
