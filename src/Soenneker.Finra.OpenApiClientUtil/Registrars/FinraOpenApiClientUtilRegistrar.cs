using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Soenneker.Finra.HttpClients.Registrars;
using Soenneker.Finra.OpenApiClientUtil.Abstract;

namespace Soenneker.Finra.OpenApiClientUtil.Registrars;

/// <summary>
/// Registers the OpenAPI client utility for dependency injection.
/// </summary>
public static class FinraOpenApiClientUtilRegistrar
{
    /// <summary>
    /// Adds <see cref="FinraOpenApiClientUtil"/> as a singleton service. <para/>
    /// </summary>
    public static IServiceCollection AddFinraOpenApiClientUtilAsSingleton(this IServiceCollection services)
    {
        services.AddFinraOpenApiHttpClientAsSingleton()
                .TryAddSingleton<IFinraOpenApiClientUtil, FinraOpenApiClientUtil>();

        return services;
    }

    /// <summary>
    /// Adds <see cref="FinraOpenApiClientUtil"/> as a scoped service. <para/>
    /// </summary>
    public static IServiceCollection AddFinraOpenApiClientUtilAsScoped(this IServiceCollection services)
    {
        services.AddFinraOpenApiHttpClientAsSingleton()
                .TryAddScoped<IFinraOpenApiClientUtil, FinraOpenApiClientUtil>();

        return services;
    }
}
