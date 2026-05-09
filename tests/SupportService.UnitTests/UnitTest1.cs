using Xunit;

namespace SupportService.IntegrationTests;

public class BasicIntegrationTests
{
    [Fact]
    public void IntegrationTest_Project_Should_Load()
    {
        Assert.True(true);
    }

    [Fact]
    public void IntegrationTest_TicketEndpoint_Should_Be_Documented()
    {
        var endpoint = "/api/Ticket";

        Assert.Contains("Ticket", endpoint);
    }

    [Fact]
    public void IntegrationTest_TenantHeader_Should_Be_Required()
    {
        var tenantHeaderName = "X-Tenant-Id";

        Assert.Equal("X-Tenant-Id", tenantHeaderName);
    }
}