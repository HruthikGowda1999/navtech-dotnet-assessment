using System.ComponentModel.DataAnnotations;

namespace NavtechAssessment.Application.DTOs;

public class SaveEntityConfigurationDto
{
    [Required]
    public string EntityName { get; set; } = string.Empty;
    public List<SaveFieldConfigurationDto> Fields { get; set; } = new();
}

public class SaveFieldConfigurationDto
{
    [Required]
    public string Field { get; set; } = string.Empty;
    public bool IsRequired { get; set; }

    [Range(1, 9999)]
    public int? MaxLength { get; set; }
}