namespace BIC_be.Service.Interfaces;

public interface IDatabaseSeederService
{
    Task SeedDatabaseAsync(CancellationToken ct = default);
}
