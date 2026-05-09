using Microsoft.EntityFrameworkCore;
using VehicleService.Domain.Suppliers;

namespace VehicleService.Infrastructure.Persistence;

public static class VehicleDataSeeder
{
    public static readonly Guid DemoSupplierId = Guid.Parse("11111111-1111-1111-1111-111111111111");

    public static async Task SeedAsync(VehicleDbContext db, CancellationToken cancellationToken)
    {
        await db.Database.MigrateAsync(cancellationToken);
        if (await db.Suppliers.AnyAsync(cancellationToken))
            return;

        var supplier = Supplier.Create("Demo Supplier", "CTR-001", 1.05m, DemoSupplierId);
        supplier.AddTier(VehicleType.StandardBus, 12000m, new DateOnly(2020, 1, 1), null);
        supplier.AddTier(VehicleType.MiniBus, 15000m, new DateOnly(2020, 1, 1), null);

        db.Suppliers.Add(supplier);
        await db.SaveChangesAsync(cancellationToken);
    }
}
