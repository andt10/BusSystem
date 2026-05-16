using Microsoft.EntityFrameworkCore;
using VehicleService.Domain.Fleet;
using VehicleService.Domain.Suppliers;

namespace VehicleService.Infrastructure.Persistence;

public static class VehicleDataSeeder
{
    public static readonly Guid DemoSupplierId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid DemoCategoryId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
    public static readonly Guid DemoVehicleId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    public static readonly Guid DemoDriverId = Guid.Parse("44444444-4444-4444-4444-444444444401");

    public static async Task SeedAsync(VehicleDbContext db, CancellationToken cancellationToken)
    {
        await db.Database.MigrateAsync(cancellationToken);

        if (!await db.VehicleFeatures.AnyAsync(cancellationToken))
        {
            db.VehicleFeatures.AddRange(
                VehicleFeature.Create("AC", "Điều hoà", Guid.Parse("f0000001-0000-0000-0000-000000000001")),
                VehicleFeature.Create("WIFI", "WiFi", Guid.Parse("f0000002-0000-0000-0000-000000000002")),
                VehicleFeature.Create("USB", "Cổng USB", Guid.Parse("f0000003-0000-0000-0000-000000000003")),
                VehicleFeature.Create("RECLINER", "Ghế nằm", Guid.Parse("f0000004-0000-0000-0000-000000000004")));
        }

        if (!await db.VehicleCategories.AnyAsync(cancellationToken))
        {
            db.VehicleCategories.AddRange(
                VehicleCategory.Create("MINIBUS", "Minibus", 16, "Xe 16 chỗ", DemoCategoryId),
                VehicleCategory.Create("MIDIBUS", "Midibus", 29, "Xe 29 chỗ"),
                VehicleCategory.Create("COACH", "Coachbus", 45, "Xe giường nằm"),
                VehicleCategory.Create("SUV", "SUV", 7, "SUV 7 chỗ"),
                VehicleCategory.Create("MINIVAN", "Minivan", 9, "Minivan 9 chỗ"));
        }

        if (!await db.Drivers.AnyAsync(cancellationToken))
        {
            db.Drivers.Add(Driver.Create("Nguyễn Văn A", "B2-123456", "0901234567", DemoDriverId));
            db.Drivers.Add(Driver.Create("Trần Văn B", "C-987654", "0912345678"));
        }

        if (await db.Suppliers.AnyAsync(cancellationToken))
            return;

        var supplier = Supplier.Create("Demo Supplier", "CTR-001", 1.05m, DemoSupplierId);
        supplier.AddTier(VehicleType.StandardBus, 12000m, new DateOnly(2020, 1, 1), null);
        supplier.AddTier(VehicleType.MiniBus, 15000m, new DateOnly(2020, 1, 1), null);
        db.Suppliers.Add(supplier);

        var vehicle = Vehicle.Create(
            "51A-12345",
            2022,
            16,
            DemoCategoryId,
            DemoSupplierId,
            [Guid.Parse("f0000001-0000-0000-0000-000000000001"), Guid.Parse("f0000002-0000-0000-0000-000000000002")],
            DemoVehicleId);

        db.FleetVehicles.Add(vehicle);
        await db.SaveChangesAsync(cancellationToken);
    }
}
