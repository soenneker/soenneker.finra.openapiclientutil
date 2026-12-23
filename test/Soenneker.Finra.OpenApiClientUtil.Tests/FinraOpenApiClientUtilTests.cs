using Soenneker.Finra.OpenApiClientUtil.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.Finra.OpenApiClientUtil.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class FinraOpenApiClientUtilTests : HostedUnitTest
{
    private readonly IFinraOpenApiClientUtil _openapiclientutil;

    public FinraOpenApiClientUtilTests(Host host) : base(host)
    {
        _openapiclientutil = Resolve<IFinraOpenApiClientUtil>(true);
    }

    [Test]
    public async System.Threading.Tasks.Task ReusesConfiguredClient()
    {
        var first = await _openapiclientutil.Get();
        var second = await _openapiclientutil.Get();
        await Assert.That(ReferenceEquals(first, second)).IsTrue();
        var request = first.Data.Group.OtcMarket.Name.WeeklySummary.ToGetRequestInformation();
        await Assert.That(request.URI.AbsoluteUri).IsEqualTo("https://api.finra.org/data/group/otcMarket/name/weeklySummary");
    }
}


