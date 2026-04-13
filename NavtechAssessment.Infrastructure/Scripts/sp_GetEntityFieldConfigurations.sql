IF EXISTS (
    SELECT * FROM sys.objects 
    WHERE type = 'P' AND name = 'sp_GetEntityFieldConfigurations'
)
    DROP PROCEDURE sp_GetEntityFieldConfigurations;
GO

CREATE PROCEDURE sp_GetEntityFieldConfigurations
    @EntityName NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        Id,
        EntityName,
        FieldName,
        IsRequired,
        MaxLength,
        FieldSource,
        CreatedAt,
        UpdatedAt
    FROM
        EntityFieldConfigurations
    WHERE
        EntityName = @EntityName;
END
GO