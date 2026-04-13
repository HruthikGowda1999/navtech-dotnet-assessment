namespace NavtechAssessment.Application.DTOs;

public class FieldConfigurationDto
{
    public string Field { get; set; } = string.Empty;
    public bool IsRequired { get; set; }
    public int? MaxLength { get; set; }
    public string Source { get; set; } = string.Empty;
}