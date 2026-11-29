using Microsoft.Extensions.DependencyInjection;
using Amiasea.Tannin.Contract.Common.Abstractions;
using Amiasea.Tannin.Ui.Core;

namespace Microsoft.Extensions.DependencyInjection;

public static class CoreUiServiceCollectionExtensions
{
    public static IServiceCollection AddCoreUi(
        this IServiceCollection services,
        Uri graphQlEndpoint)
    {
        services
            .AddCoreClient()
            .ConfigureHttpClient(client =>
                client.BaseAddress = graphQlEndpoint);

        services.AddSingleton<IUiCapability, CoreUiCapability>();

        return services;
    }
}