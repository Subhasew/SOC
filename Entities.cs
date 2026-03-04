namespace CozyComfort.Api.Models;

public class BlanketModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Material { get; set; } = string.Empty;
    public string Size { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public decimal Price { get; set; }
}

public class Distributor
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
}

public class Seller
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int DistributorId { get; set; }
    public string ContactEmail { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
}

public class ManufacturerInventory
{
    public int Id { get; set; }
    public int BlanketModelId { get; set; }
    public int Quantity { get; set; }
    public int ProductionCapacityPerDay { get; set; }
    public int LeadTimeDays { get; set; }
}

public class DistributorInventory
{
    public int Id { get; set; }
    public int DistributorId { get; set; }
    public int BlanketModelId { get; set; }
    public int Quantity { get; set; }
}

public class SellerInventory
{
    public int Id { get; set; }
    public int SellerId { get; set; }
    public int BlanketModelId { get; set; }
    public int Quantity { get; set; }
}

public class CustomerOrder
{
    public int Id { get; set; }
    public int SellerId { get; set; }
    public int BlanketModelId { get; set; }
    public int Quantity { get; set; }
    public CozyComfort.Shared.DTOs.OrderStatus Status { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
