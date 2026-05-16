using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using VehicleService.Domain.Fleet;

namespace VehicleService.Infrastructure.Storage;

public sealed class LocalVehicleImageStorage(IHostEnvironment env, IConfiguration configuration) : IVehicleImageStorage
{
    private static readonly HashSet<string> AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];
    private const long MaxBytes = 5 * 1024 * 1024;

    public async Task<string> SaveAsync(Guid vehicleId, Stream content, string fileName, CancellationToken cancellationToken = default)
    {
        var ext = Path.GetExtension(fileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(ext))
            throw new InvalidOperationException("Unsupported image format.");

        var root = GetUploadRoot();
        Directory.CreateDirectory(root);

        var relative = Path.Combine("vehicles", $"{vehicleId}{ext}").Replace('\\', '/');
        var fullPath = Path.Combine(env.ContentRootPath, root, "vehicles", $"{vehicleId}{ext}");
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

        await using var fs = new FileStream(fullPath, FileMode.Create, FileAccess.Write, FileShare.None);
        var buffer = new byte[81920];
        long total = 0;
        int read;
        while ((read = await content.ReadAsync(buffer.AsMemory(0, buffer.Length), cancellationToken)) > 0)
        {
            total += read;
            if (total > MaxBytes)
            {
                await fs.DisposeAsync();
                File.Delete(fullPath);
                throw new InvalidOperationException("Image exceeds 5 MB limit.");
            }

            await fs.WriteAsync(buffer.AsMemory(0, read), cancellationToken);
        }

        return relative;
    }

    public Task DeleteAsync(string relativePath, CancellationToken cancellationToken = default)
    {
        var fullPath = Path.Combine(env.ContentRootPath, GetUploadRoot(), relativePath.Replace('/', Path.DirectorySeparatorChar));
        if (File.Exists(fullPath))
            File.Delete(fullPath);
        return Task.CompletedTask;
    }

    private string GetUploadRoot() =>
        configuration["VehicleImages:Root"] ?? "uploads";
}
