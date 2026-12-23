using Microsoft.Kiota.Abstractions.Authentication;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.Finra.HttpClients.Abstract;
using Soenneker.Finra.OpenApiClientUtil.Abstract;
using Soenneker.Finra.OpenApiClient;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.Finra.OpenApiClientUtil;

public sealed class FinraOpenApiClientUtil : IFinraOpenApiClientUtil
{
    private readonly AsyncSingleton<FinraOpenApiClient> _client;

    public FinraOpenApiClientUtil(IFinraOpenApiHttpClient httpClientUtil)
    {
        _client = new AsyncSingleton<FinraOpenApiClient>(async token =>
        {
            HttpClient httpClient = await httpClientUtil.Get(token).NoSync();

            var requestAdapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider(), httpClient: httpClient)
            {
                BaseUrl = httpClient.BaseAddress!.AbsoluteUri.TrimEnd('/')
            };

            return new FinraOpenApiClient(requestAdapter);
        });
    }

    public ValueTask<FinraOpenApiClient> Get(CancellationToken cancellationToken = default)
    {
        return _client.Get(cancellationToken);
    }

    public void Dispose()
    {
        _client.Dispose();
    }

    public ValueTask DisposeAsync()
    {
        return _client.DisposeAsync();
    }
}

