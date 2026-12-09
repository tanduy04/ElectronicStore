using System.Net;
using System.Net.Http.Json;
using ElectronicStore.Api.IntegrationTests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Swashbuckle.AspNetCore.Swagger;

namespace ElectronicStore.Api.IntegrationTests.Hosting;

public class StartupTests(ApiFactory factory) : IntegrationTest(factory)
{
    [Theory]
    [InlineData("JwtSettings:SecretKey", "too-short")]
    [InlineData("VNPay:HashSecret", "")]
    [InlineData("AppSettings:BaseUrl", "not-a-url")]
    [InlineData("AppSettings:FrontendUrl", "not-a-url")]
    [InlineData("AppSettings:TimeZone", "Mars/Olympus")]
    [InlineData("ForwardedHeaders:KnownNetworks:0", "not-a-network")]
    [InlineData("ForwardedHeaders:KnownProxies:0", "not-an-ip")]
    public void Startup_fails_fast_on_invalid_settings(string key, string value)
    {
        using var broken = Factory.WithWebHostBuilder(builder => builder.UseSetting(key, value));

        var error = Assert.Throws<OptionsValidationException>(() => broken.CreateClient());

        Assert.Contains(key.Split(':')[1], error.Message);
    }

    [Fact]
    public async Task Unhandled_errors_return_problem_details_without_internal_details()
    {
        await Data.VoucherAsync("FIRST");
        await using var rejected = await Factory.RejectInsertsAsync("Voucher");
        var admin = await LoginAsync((await Data.AdminAsync()).Account);

        var response = await admin.PostAsJsonAsync("api/Voucher", new
        {
            voucherCode = "REJECTED",
            voucherName = "Rejected",
            discountType = "amount",
            discountValue = 1000,
            quantity = 1,
            startDate = DateTime.Now,
            endDate = DateTime.Now.AddDays(1),
            isActive = true
        });
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains("traceId", body);
        Assert.DoesNotContain("Voucher", body);
        Assert.DoesNotContain("duplicate key", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Swagger_document_builds_for_every_endpoint()
    {
        var document = Factory.Services.GetRequiredService<ISwaggerProvider>().GetSwagger("v1");

        Assert.Contains("/api/recycle-bin/{bin}/{id}/restore", document.Paths.Keys);
        Assert.Contains("/api/audit-logs", document.Paths.Keys);
    }
}
