using MassTransit;
using Shared.Contracts;
using VehicleService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace VehicleService.API.Consumers;

public class VehicleBookedConsumer : IConsumer<VehicleBookedEvent>
{
    private readonly VehicleDbContext _context;

    public VehicleBookedConsumer(VehicleDbContext context)
    {
        _context = context;
    }

    public async Task Consume(
        ConsumeContext<VehicleBookedEvent> context)
    {
        var vehicle = await _context.Vehicles
            .FirstOrDefaultAsync(v =>
                v.Id == context.Message.VehicleId);

        if (vehicle == null)
        {
            return;
        }

        vehicle.IsAvailable = false;

        await _context.SaveChangesAsync();

        Console.WriteLine(
            $"Vehicle {vehicle.Id} marked unavailable");
    }
}