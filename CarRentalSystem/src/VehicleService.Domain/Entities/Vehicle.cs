namespace VehicleService.Domain.Entities;

public class Vehicle
{
    public Guid Id { get; set; }

    public string Brand { get; set; } = string.Empty;

    public string Model { get; set; } = string.Empty;

    public int Year { get; set; }

    public decimal PricePerDay { get; set; }

    public bool IsAvailable { get; set; } = true;
}