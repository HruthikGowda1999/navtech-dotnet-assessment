using NavtechAssessment.Domain.Entities;

namespace NavtechAssessment.Application.Interfaces;

public interface IEntityConfigurationRepository
{
    Task<IEnumerable<EntityFieldConfiguration>> GetByEntityNameAsync(string entityName);

    Task BulkUpsertAsync(IEnumerable<EntityFieldConfiguration> configurations);

    Task DeleteStaleConfigurationsAsync(string entityName, IEnumerable<string> activeFieldNames);
}