using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using NavtechAssessment.Application.Interfaces;
using NavtechAssessment.Domain.Entities;
using NavtechAssessment.Infrastructure.Data;

namespace NavtechAssessment.Infrastructure.Repositories;

public class EntityConfigurationRepository : IEntityConfigurationRepository
{
    private readonly AppDbContext _context;

    public EntityConfigurationRepository(AppDbContext context)
    {
        _context = context;
    }

    // Uses stored procedure to get configs
    public async Task<IEnumerable<EntityFieldConfiguration>> GetByEntityNameAsync(string entityName)
    {
        var param = new SqlParameter("@EntityName", entityName);

        return await _context.EntityFieldConfigurations
            .FromSqlRaw("EXEC sp_GetEntityFieldConfigurations @EntityName", param)
            .ToListAsync();
    }

    // Bulk upsert — insert or update per field
    public async Task BulkUpsertAsync(IEnumerable<EntityFieldConfiguration> configurations)
    {
        foreach (var config in configurations)
        {
            var existing = await _context.EntityFieldConfigurations
                .FirstOrDefaultAsync(e =>
                    e.EntityName == config.EntityName &&
                    e.FieldName == config.FieldName);

            if (existing != null)
            {
                // Update
                existing.IsRequired = config.IsRequired;
                existing.MaxLength = config.MaxLength;
                existing.FieldSource = config.FieldSource;
                existing.UpdatedAt = DateTime.UtcNow;
            }
            else
            {
                // Insert
                config.CreatedAt = DateTime.UtcNow;
                await _context.EntityFieldConfigurations.AddAsync(config);
            }
        }

        await _context.SaveChangesAsync();
    }

    // Cleanup — remove configs not in active fields list
    public async Task DeleteStaleConfigurationsAsync(
        string entityName,
        IEnumerable<string> activeFieldNames)
    {
        var staleConfigs = await _context.EntityFieldConfigurations
            .Where(e => e.EntityName == entityName &&
                        !activeFieldNames.Contains(e.FieldName))
            .ToListAsync();

        if (staleConfigs.Any())
        {
            _context.EntityFieldConfigurations.RemoveRange(staleConfigs);
            await _context.SaveChangesAsync();
        }
    }
}