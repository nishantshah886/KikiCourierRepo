using KikiCourier.Domain.Entities;
using KikiCourier.Application.Models;

namespace KikiCourier.Application.Services;

public class DeliveryTimeService
{
    public List<DeliveryResult> Calculate(
        List<Package> packages,
        int vehicleCount,
        double speed,
        double maxWeight)
    {
        var vehicles = Enumerable.Range(1, vehicleCount)
            .Select(id => new Vehicle(id))
            .ToList();

        var results = new List<DeliveryResult>();

        while (packages.Any())
        {
            var vehicle = vehicles
                .OrderBy(v => v.AvailableAt)
                .First();

            // 1️⃣ Select best shipment (write helper method)
            // 2️⃣ Calculate delivery time
            // 3️⃣ Update vehicle.AvailableAt
            // 4️⃣ Remove delivered packages
        }

        return results;
    }
}