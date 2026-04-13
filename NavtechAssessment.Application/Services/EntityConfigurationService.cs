using NavtechAssessment.Application.DTOs;
using NavtechAssessment.Application.Interfaces;
using NavtechAssessment.Domain.Entities;

namespace NavtechAssessment.Application.Services;

public class EntityConfigurationService
{
    private readonly IEntityConfigurationRepository _repository;
    private readonly IFieldSourceService _fieldSourceService;

    public EntityConfigurationService(
        IEntityConfigurationRepository repository,
        IFieldSourceService fieldSourceService)
    {
        _repository = repository;
        _fieldSourceService = fieldSourceService;
    }

    /// <summary>
    /// used to fetch
    /// </summary>
    /// <param name="entityName"></param>
    /// <returns></returns>
    public async Task<EntityConfigurationDto> GetConfigurationAsync(string entityName)
    {
        var defaultFieldsTask = _fieldSourceService.GetDefaultFieldsAsync(entityName);
        var customFieldsTask = _fieldSourceService.GetCustomFieldsAsync(entityName);
        await Task.WhenAll(defaultFieldsTask, customFieldsTask);

        var defaultFields = defaultFieldsTask.Result;
        var customFields = customFieldsTask.Result;

        var allFields = defaultFields
            .Select(f => new { FieldName = f, Source = "Source1" })
            .Concat(customFields.Select(f => new { FieldName = f, Source = "Source2" }))
            .ToList();

        var dbConfigs = await _repository.GetByEntityNameAsync(entityName);
        var dbConfigDict = dbConfigs.ToDictionary(c => c.FieldName, c => c);

        var fields = allFields.Select(f =>
        {
            dbConfigDict.TryGetValue(f.FieldName, out var dbConfig);
            return new FieldConfigurationDto
            {
                Field = f.FieldName,
                IsRequired = dbConfig?.IsRequired ?? false,
                MaxLength = dbConfig?.MaxLength,
                Source = f.Source
            };
        }).ToList();

        return new EntityConfigurationDto
        {
            EntityName = entityName,
            Fields = fields
        };
    }

    /// <summary>
    /// used save the configutarions
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task SaveConfigurationAsync(SaveEntityConfigurationDto dto)
    {
        var configurations = dto.Fields.Select(f => new EntityFieldConfiguration
        {
            EntityName = dto.EntityName,
            FieldName = f.Field,
            IsRequired = f.IsRequired,
            MaxLength = f.MaxLength,
            UpdatedAt = DateTime.UtcNow
        }).ToList();

        await _repository.BulkUpsertAsync(configurations);
    }

    /// <summary>
    /// used delete the staled configuration
    /// </summary>
    /// <param name="entityName"></param>
    /// <returns></returns>
    public async Task CleanupStaleConfigurationsAsync(string entityName)
    {
        var defaultFields = await _fieldSourceService.GetDefaultFieldsAsync(entityName);
        var customFields = await _fieldSourceService.GetCustomFieldsAsync(entityName);

        var activeFields = defaultFields.Concat(customFields).ToList();

        await _repository.DeleteStaleConfigurationsAsync(entityName, activeFields);
    }
}