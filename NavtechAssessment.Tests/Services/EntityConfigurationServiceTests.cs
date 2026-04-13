using FluentAssertions;
using Moq;
using NavtechAssessment.Application.DTOs;
using NavtechAssessment.Application.Interfaces;
using NavtechAssessment.Application.Services;
using NavtechAssessment.Domain.Entities;

namespace NavtechAssessment.Tests.Services;

public class EntityConfigurationServiceTests
{
    private readonly Mock<IEntityConfigurationRepository> _repositoryMock;
    private readonly Mock<IFieldSourceService> _fieldSourceServiceMock;
    private readonly EntityConfigurationService _service;

    public EntityConfigurationServiceTests()
    {
        _repositoryMock = new Mock<IEntityConfigurationRepository>();
        _fieldSourceServiceMock = new Mock<IFieldSourceService>();
        _service = new EntityConfigurationService(
            _repositoryMock.Object,
            _fieldSourceServiceMock.Object);
    }

    /// <summary>
    /// used to get the configurations of both resource
    /// </summary>
    /// <returns></returns>
    [Fact]
    public async Task GetConfigurationAsync_ShouldReturnMergedFields_WhenBothSourcesReturnData()
    {
        var entityName = "Product";

        _fieldSourceServiceMock
            .Setup(s => s.GetDefaultFieldsAsync(entityName))
            .ReturnsAsync(new[] { "Field1", "Field2" });

        _fieldSourceServiceMock
            .Setup(s => s.GetCustomFieldsAsync(entityName))
            .ReturnsAsync(new[] { "CField1" });

        _repositoryMock
            .Setup(r => r.GetByEntityNameAsync(entityName))
            .ReturnsAsync(new List<EntityFieldConfiguration>
            {
                new() {
                    EntityName = entityName,
                    FieldName = "Field1",
                    IsRequired = true,
                    MaxLength = 50,
                    FieldSource = "Source1"
                }
            });

        var result = await _service.GetConfigurationAsync(entityName);

        result.Should().NotBeNull();
        result.EntityName.Should().Be(entityName);
        result.Fields.Should().HaveCount(3);
    }

    /// <summary>
    /// used to get the configurations when db config exist
    /// </summary>
    /// <returns></returns>
    [Fact]
    public async Task GetConfigurationAsync_ShouldSetIsRequiredFromDb_WhenDbConfigExists()
    {
        var entityName = "Product";

        _fieldSourceServiceMock
            .Setup(s => s.GetDefaultFieldsAsync(entityName))
            .ReturnsAsync(new[] { "Field1" });

        _fieldSourceServiceMock
            .Setup(s => s.GetCustomFieldsAsync(entityName))
            .ReturnsAsync(Array.Empty<string>());

        _repositoryMock
            .Setup(r => r.GetByEntityNameAsync(entityName))
            .ReturnsAsync(new List<EntityFieldConfiguration>
            {
                new() {
                    EntityName = entityName,
                    FieldName = "Field1",
                    IsRequired = true,
                    MaxLength = 100,
                    FieldSource = "Source1"
                }
            });

        var result = await _service.GetConfigurationAsync(entityName);

        var field = result.Fields.First(f => f.Field == "Field1");
        field.IsRequired.Should().BeTrue();
        field.MaxLength.Should().Be(100);
        field.Source.Should().Be("Source1");
    }

    /// <summary>
    /// used to get the configurations when no db config exist
    /// </summary>
    /// <returns></returns>
    [Fact]
    public async Task GetConfigurationAsync_ShouldSetDefaultValues_WhenNoDbConfigExists()
    {
        var entityName = "Product";

        _fieldSourceServiceMock
            .Setup(s => s.GetDefaultFieldsAsync(entityName))
            .ReturnsAsync(new[] { "Field1" });

        _fieldSourceServiceMock
            .Setup(s => s.GetCustomFieldsAsync(entityName))
            .ReturnsAsync(Array.Empty<string>());

        _repositoryMock
            .Setup(r => r.GetByEntityNameAsync(entityName))
            .ReturnsAsync(new List<EntityFieldConfiguration>());

        var result = await _service.GetConfigurationAsync(entityName);

        var field = result.Fields.First();
        field.IsRequired.Should().BeFalse();
        field.MaxLength.Should().BeNull();
    }
    
    /// <summary>
    /// used to get the configuration with both source
    /// </summary>
    /// <returns></returns>
    [Fact]
    public async Task GetConfigurationAsync_ShouldReturnEmpty_WhenBothSourcesReturnNoFields()
    {
        var entityName = "Product";

        _fieldSourceServiceMock
            .Setup(s => s.GetDefaultFieldsAsync(entityName))
            .ReturnsAsync(Array.Empty<string>());

        _fieldSourceServiceMock
            .Setup(s => s.GetCustomFieldsAsync(entityName))
            .ReturnsAsync(Array.Empty<string>());

        _repositoryMock
            .Setup(r => r.GetByEntityNameAsync(entityName))
            .ReturnsAsync(new List<EntityFieldConfiguration>());

        var result = await _service.GetConfigurationAsync(entityName);

        result.Fields.Should().BeEmpty();
    }

    /// <summary>
    /// used to insert the correct data
    /// </summary>
    /// <returns></returns>
    [Fact]
    public async Task SaveConfigurationAsync_ShouldCallBulkUpsert_WithCorrectData()
    {
        var dto = new SaveEntityConfigurationDto
        {
            EntityName = "Product",
            Fields = new List<SaveFieldConfigurationDto>
            {
                new() { Field = "Field1", IsRequired = true, MaxLength = 50 },
                new() { Field = "Field2", IsRequired = false, MaxLength = 100 }
            }
        };

        _repositoryMock
            .Setup(r => r.BulkUpsertAsync(It.IsAny<IEnumerable<EntityFieldConfiguration>>()))
            .Returns(Task.CompletedTask);

        await _service.SaveConfigurationAsync(dto);

        _repositoryMock.Verify(r =>
            r.BulkUpsertAsync(It.Is<IEnumerable<EntityFieldConfiguration>>(configs =>
                configs.Count() == 2 &&
                configs.All(c => c.EntityName == "Product"))),
            Times.Once);
    }

    /// <summary>
    /// used to save all the bulk configurations
    /// </summary>
    /// <returns></returns>
    [Fact]
    public async Task SaveConfigurationAsync_ShouldCallBulkUpsert_Once()
    {
        var dto = new SaveEntityConfigurationDto
        {
            EntityName = "Product",
            Fields = new List<SaveFieldConfigurationDto>
            {
                new() { Field = "Field1", IsRequired = true }
            }
        };

        _repositoryMock
            .Setup(r => r.BulkUpsertAsync(It.IsAny<IEnumerable<EntityFieldConfiguration>>()))
            .Returns(Task.CompletedTask);

        await _service.SaveConfigurationAsync(dto);

        _repositoryMock.Verify(r =>
            r.BulkUpsertAsync(It.IsAny<IEnumerable<EntityFieldConfiguration>>()),
            Times.Once);
    }

    /// <summary>
    /// used to clean up the stale configuration
    /// </summary>
    /// <returns></returns>
    [Fact]
    public async Task CleanupStaleConfigurationsAsync_ShouldCallDelete_WithActiveFields()
    {
        var entityName = "Product";

        _fieldSourceServiceMock
            .Setup(s => s.GetDefaultFieldsAsync(entityName))
            .ReturnsAsync(new[] { "Field1", "Field2" });

        _fieldSourceServiceMock
            .Setup(s => s.GetCustomFieldsAsync(entityName))
            .ReturnsAsync(new[] { "CField1" });

        _repositoryMock
            .Setup(r => r.DeleteStaleConfigurationsAsync(
                entityName,
                It.IsAny<IEnumerable<string>>()))
            .Returns(Task.CompletedTask);

        await _service.CleanupStaleConfigurationsAsync(entityName);

        _repositoryMock.Verify(r =>
            r.DeleteStaleConfigurationsAsync(
                entityName,
                It.Is<IEnumerable<string>>(fields =>
                    fields.Contains("Field1") &&
                    fields.Contains("Field2") &&
                    fields.Contains("CField1"))),
            Times.Once);
    }
}