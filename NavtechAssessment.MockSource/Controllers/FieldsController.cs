using Microsoft.AspNetCore.Mvc;

namespace NavtechAssessment.MockSource.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class FieldsController : ControllerBase
{
    /// <summary>
    /// mock api to get the data
    /// </summary>
    /// <param name="entity"></param>
    /// <returns></returns>
    [HttpGet("default/{entity}")]
    public IActionResult GetDefaultFields(string entity)
    {
        var data = entity.ToLower() switch
        {
            "product" => new[] { "Field1", "Field2", "Field3", "Field4", "Field5" },
            "order"   => new[] { "Field1", "Field2", "Field3" },
            _         => Array.Empty<string>()
        };
        return Ok(data);
    }

    /// <summary>
    /// mock api to get the data
    /// </summary>
    /// <param name="entity"></param>
    /// <returns></returns>
    [HttpGet("custom/{entity}")]
    public IActionResult GetCustomFields(string entity)
    {
        var data = entity.ToLower() switch
        {
            "product" => new[] { "CField1", "CField2", "CField3" },
            "order"   => new[] { "CField1", "CField2" },
            _         => Array.Empty<string>()
        };
        return Ok(data);
    }
}