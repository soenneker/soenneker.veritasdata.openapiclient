using System.Threading.Tasks;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.VeritasData.OpenApiClient.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class VeritasDataOpenApiClientTests : HostedUnitTest
{
    public VeritasDataOpenApiClientTests(Host host) : base(host)
    {
    }

    [Test]
    public async Task BuildsProviderRequest()
    {
        using var adapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider());
        var client = new VeritasDataOpenApiClient(adapter);
        var request = client.V1.Next["AAPL"].ToGetRequestInformation();
        await Assert.That(request.URI.AbsoluteUri).IsEqualTo("https://api.veritasdata.dev/v1/next/AAPL");
    }
}
