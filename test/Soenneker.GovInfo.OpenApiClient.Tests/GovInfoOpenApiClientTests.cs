using System.Threading.Tasks;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.GovInfo.OpenApiClient.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class GovInfoOpenApiClientTests : HostedUnitTest
{
    public GovInfoOpenApiClientTests(Host host) : base(host)
    {
    }

    [Test]
    public async Task BuildsProviderRequest()
    {
        using var adapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider());
        var client = new GovInfoOpenApiClient(adapter);
        var request = client.Collections.ToGetRequestInformation();
        await Assert.That(request.URI.AbsoluteUri).IsEqualTo("https://api.govinfo.gov/collections");
    }
}
