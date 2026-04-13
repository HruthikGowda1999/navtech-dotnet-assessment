using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NavtechAssessment.Application.Interfaces;
using NavtechAssessment.Application.Services;
using NavtechAssessment.Infrastructure.Data;
using NavtechAssessment.Infrastructure.Repositories;
using NavtechAssessment.Infrastructure.Services;

namespace NavtechAssessment.Infrastructure.Extensions;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IEntityConfigurationRepository,
            EntityConfigurationRepository>();

        services.AddHttpClient<IFieldSourceService, FieldSourceService>();

        services.AddScoped<EntityConfigurationService>();

        return services;
    }
}