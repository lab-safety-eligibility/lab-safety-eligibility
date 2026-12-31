using System.Net;
using System.Text.RegularExpressions;
using DataAccess;
using DataAccess.Seed;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Testing;

public sealed class LabSafetyFactory : WebApplicationFactory<Program>
{
    private readonly string _connectionString;

    public LabSafetyFactory(string connectionString)
    {
        _connectionString = connectionString;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureServices(services =>
        {
            services.RemoveAll(typeof(DbContextOptions<LabSafetyDbContext>));
            services.RemoveAll(typeof(LabSafetyDbContext));
            services.AddDbContext<LabSafetyDbContext>(options => options.UseNpgsql(_connectionString));
        });
    }
}

public class SmokeTests : IAsyncLifetime
{
    private LabSafetyFactory _factory = null!;
    private HttpClient _client = null!;

    public async Task InitializeAsync()
    {
        await PostgresTestDb.ResetAsync();
        var connectionString = await PostgresTestDb.GetConnectionStringAsync();
        _factory = new LabSafetyFactory(connectionString);
        _client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LabSafetyDbContext>();
        await DbSeeder.SeedAsync(db);
    }

    public Task DisposeAsync()
    {
        _client.Dispose();
        _factory.Dispose();
        return Task.CompletedTask;
    }

    [Theory]
    [InlineData("/")]
    [InlineData("/Eligibility")]
    [InlineData("/TrainingRecords")]
    [InlineData("/Audit")]
    [InlineData("/health")]
    public async Task MainPagesReturnOk(string path)
    {
        var response = await _client.GetAsync(path);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task EligibilityPageShowsTheCheckForm()
    {
        var response = await _client.GetAsync("/Eligibility");
        var html = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("name=\"personId\"", html);
        Assert.Contains("name=\"labId\"", html);
        Assert.Contains("name=\"checkDate\"", html);
    }

    [Fact]
    public async Task ExceptionsRequireSignIn()
    {
        var list = await _client.GetAsync("/Exceptions");
        var create = await _client.GetAsync("/Exceptions/Create");

        Assert.Equal(HttpStatusCode.Redirect, list.StatusCode);
        Assert.Equal(HttpStatusCode.Redirect, create.StatusCode);
        Assert.Contains("/Account/Login", list.Headers.Location?.OriginalString);
    }

    [Fact]
    public async Task ImportRequiresSignIn()
    {
        var response = await _client.GetAsync("/TrainingRecords/Import");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
    }

    [Fact]
    public async Task EligibilityApiReturnsResult()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LabSafetyDbContext>();
        var person = await db.Persons.FirstAsync();
        var lab = await db.Labs.FirstAsync();

        var response = await _client.GetAsync(
            $"/api/eligibility?personId={person.Id}&labId={lab.Id}&date=2026-12-31");
        var json = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("isEligible", json);
    }

    [Fact]
    public async Task ReportsAndNotificationsRequireSignIn()
    {
        var reports = await _client.GetAsync("/Reports");
        var notifications = await _client.GetAsync("/Notifications");

        Assert.Equal(HttpStatusCode.Redirect, reports.StatusCode);
        Assert.Equal(HttpStatusCode.Redirect, notifications.StatusCode);
    }

    [Fact]
    public async Task AuditExportRequiresSignIn()
    {
        var response = await _client.GetAsync("/Audit/Export");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains("/Account/Login", response.Headers.Location?.OriginalString);
    }

    [Fact]
    public async Task SignInAllowsProfileAndAuditExport()
    {
        var loginPage = await _client.GetAsync("/Account/Login");
        var html = await loginPage.Content.ReadAsStringAsync();
        var token = Regex.Match(html, "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"")
            .Groups[1]
            .Value;

        Assert.False(string.IsNullOrWhiteSpace(token));

        var login = await _client.PostAsync("/Account/Login", new FormUrlEncodedContent(
            new Dictionary<string, string>
            {
                ["Email"] = "can.aydin@example.test",
                ["Password"] = "LabSafety!2026",
                ["__RequestVerificationToken"] = token
            }));

        Assert.Equal(HttpStatusCode.Redirect, login.StatusCode);

        var profile = await _client.GetAsync("/Account/Profile");
        var export = await _client.GetAsync("/Audit/Export");

        Assert.Equal(HttpStatusCode.OK, profile.StatusCode);
        Assert.Equal(HttpStatusCode.OK, export.StatusCode);
        Assert.Equal("text/csv", export.Content.Headers.ContentType?.MediaType);

        foreach (var path in new[] { "/Manage", "/Persons", "/TrainingTypes", "/LabCategories", "/Labs", "/Reports", "/Notifications", "/TrainingRecords/Import" })
        {
            var page = await _client.GetAsync(path);
            Assert.Equal(HttpStatusCode.OK, page.StatusCode);
        }

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LabSafetyDbContext>();
        var person = await db.Persons.FirstAsync();
        var lab = await db.Labs.FirstAsync();
        var details = await _client.GetAsync($"/Persons/Details/{person.Id}");
        var pass = await _client.GetAsync(
            $"/Eligibility/Pass?personId={person.Id}&labId={lab.Id}&date=2026-12-31");

        Assert.Equal(HttpStatusCode.OK, details.StatusCode);
        Assert.Equal(HttpStatusCode.OK, pass.StatusCode);
    }

    [Fact]
    public async Task DashboardShowsComplianceAndRecentChecks()
    {
        var response = await _client.GetAsync("/");
        var html = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("brand-mark", html);
        Assert.Contains("window-titlebar", html);
        Assert.Contains("taskbar", html);
        Assert.Contains("Start", html);
        Assert.Contains("Training and access status", html);
        Assert.Contains("Compliance snapshot", html);
        Assert.Contains("Recent eligibility checks", html);
    }

    [Fact]
    public async Task LoginWithoutAntiForgeryTokenIsRejected()
    {
        var response = await _client.PostAsync("/Account/Login", new FormUrlEncodedContent(
            new Dictionary<string, string>
            {
                ["Email"] = "can.aydin@example.test",
                ["Password"] = "LabSafety!2026"
            }));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task SecurityHeadersArePresent()
    {
        var response = await _client.GetAsync("/");

        Assert.Equal("nosniff", response.Headers.GetValues("X-Content-Type-Options").Single());
        Assert.Equal("DENY", response.Headers.GetValues("X-Frame-Options").Single());
        Assert.Equal("no-referrer", response.Headers.GetValues("Referrer-Policy").Single());
        Assert.Contains("default-src 'self'", response.Headers.GetValues("Content-Security-Policy").Single());
    }
}
