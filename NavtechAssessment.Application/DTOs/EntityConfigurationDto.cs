namespace NavtechAssessment.Application.DTOs;

public class EntityConfigurationDto
{
    public string EntityName { get; set; } = string.Empty;
    public List<FieldConfigurationDto> Fields { get; set; } = new();
}