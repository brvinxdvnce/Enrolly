using Enrolly.AdminClient.Services;
using Microsoft.Extensions.Options;

namespace Enrolly.AdminClient;

public static class ServiceCollectionExtensions
{
    public static IHttpClientBuilder AddTypedServiceClient<TClient>(
        this IServiceCollection services,
        Func<ServicesSettings, string> endpointSelector,
        bool withAuth = true)
        where TClient : class
    {
        var builder = services.AddHttpClient<TClient>((sp, client) =>
        {
            var settings = sp.GetRequiredService<IOptions<ServicesSettings>>().Value;
            client.BaseAddress = new Uri(endpointSelector(settings));
        });

        if (withAuth)
            builder.AddHttpMessageHandler<JwtCookieHandler>();

        return builder;
    }
}