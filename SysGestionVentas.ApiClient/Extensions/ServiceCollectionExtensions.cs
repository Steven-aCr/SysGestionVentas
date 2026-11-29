using Microsoft.Extensions.DependencyInjection;
using SysGestionVentas.ApiClient.Config;
using SysGestionVentas.ApiClient.Services.Implementaciones;
using SysGestionVentas.ApiClient.Services.Interfaces;

namespace SysGestionVentas.ApiClient.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApiClient<TAuthorizationHandler>(
        this IServiceCollection services,
        ApiConfig config)
        where TAuthorizationHandler : DelegatingHandler
    {
        if (string.IsNullOrWhiteSpace(config.BaseUrl))
            throw new InvalidOperationException(
                "Falta ApiConfig:BaseUrl en wwwroot/appsettings.json.");

        if (!Uri.TryCreate(config.BaseUrl, UriKind.Absolute, out var baseUri))
            throw new InvalidOperationException(
                $"ApiConfig:BaseUrl no es una URL absoluta válida: {config.BaseUrl}");

        services.AddHttpClient<IAuthApiService, AuthApiService>(client =>
            client.BaseAddress = baseUri);

        services.AddHttpClient<IProductoApiService, ProductoApiService>(client =>
            client.BaseAddress = baseUri)
            .AddHttpMessageHandler<TAuthorizationHandler>();

        services.AddHttpClient<ICategoriaApiService, CategoriaApiService>(client =>
            client.BaseAddress = baseUri)
            .AddHttpMessageHandler<TAuthorizationHandler>();

        services.AddHttpClient<IDepartamentoApiService, DepartamentoApiService>(client =>
            client.BaseAddress = baseUri)
            .AddHttpMessageHandler<TAuthorizationHandler>();

        services.AddHttpClient<IInventarioApiService, InventarioApiService>(client =>
            client.BaseAddress = baseUri)
            .AddHttpMessageHandler<TAuthorizationHandler>();

        services.AddHttpClient<IMovimientoInventarioApiService, MovimientoInventarioApiService>(client =>
            client.BaseAddress = baseUri)
            .AddHttpMessageHandler<TAuthorizationHandler>();

        services.AddHttpClient<IAdministracionApiService, AdministracionApiService>(client =>
            client.BaseAddress = baseUri)
            .AddHttpMessageHandler<TAuthorizationHandler>();

        services.AddHttpClient<IEmpleadoApiService, EmpleadoApiService>(client =>
            client.BaseAddress = baseUri)
            .AddHttpMessageHandler<TAuthorizationHandler>();

        return services;
    }
}