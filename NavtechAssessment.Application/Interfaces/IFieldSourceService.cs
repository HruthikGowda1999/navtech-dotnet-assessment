namespace NavtechAssessment.Application.Interfaces;

public interface IFieldSourceService
{
    Task<IEnumerable<string>> GetDefaultFieldsAsync(string entityName);
    Task<IEnumerable<string>> GetCustomFieldsAsync(string entityName);
}