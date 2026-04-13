using Microsoft.AspNetCore.Mvc;
using NavtechAssessment.Application.DTOs;
using NavtechAssessment.Application.Services;

namespace NavtechAssessment.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class EntityConfigurationController : ControllerBase
{
    private readonly EntityConfigurationService _service;
    private readonly ILogger<EntityConfigurationController> _logger;

    public EntityConfigurationController(
        EntityConfigurationService service,
        ILogger<EntityConfigurationController> logger)
    {
        _service = service;
        _logger = logger;
    }

    /// <summary>
    /// used to get the the configuration based on the entityName
    /// </summary>
    /// <param name="entityName"></param>
    /// <returns></returns>
    [HttpGet("get-configuration-by-name/{entityName}")] 
    [ProducesResponseType(typeof(EntityConfigurationDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetConfiguration(string entityName)
    {
        _logger.LogInformation("Getting configuration for entity: {EntityName}", entityName);

        var result = await _service.GetConfigurationAsync(entityName);

        if (result == null || !result.Fields.Any())
            return NotFound($"No configuration found for entity: {entityName}");

        return Ok(result);
    }

    /// <summary>
    /// used to save the configuration
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    [HttpPost("create")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SaveConfiguration(
        [FromBody] SaveEntityConfigurationDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        _logger.LogInformation("Saving configuration for entity: {EntityName}", dto.EntityName);

        await _service.SaveConfigurationAsync(dto);

        return Ok(new { Message = "Configuration saved successfully." });
    }

    /// <summary>
    /// used to delete the configuration
    /// </summary>
    /// <param name="entityName"></param>
    /// <returns></returns>
    [HttpDelete("delete/{entityName}/cleanup")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CleanupStaleConfigurations(string entityName)
    {
        _logger.LogInformation("Cleaning up stale configurations for entity: {EntityName}", entityName);

        await _service.CleanupStaleConfigurationsAsync(entityName);

        return Ok(new { Message = "Stale configurations cleaned up successfully." });
    }
}