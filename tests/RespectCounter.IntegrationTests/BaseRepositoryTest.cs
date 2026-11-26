using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using RespectCounter.Domain.Model;
using RespectCounter.Infrastructure.Identity;
using RespectCounter.Infrastructure;

namespace RespectCounter.IntegrationTests;

public abstract class BaseIntegrationTest : IClassFixture<IntegrationTestWebAppFactory>, IAsyncLifetime
{
    private readonly IntegrationTestWebAppFactory _factory;
    protected readonly HttpClient _client;
    protected readonly RespectDbContext _context;
    protected Guid TestUserId { get; private set; }
    private readonly IServiceScope _scope;
    private readonly CancellationTokenSource _cts = new (TimeSpan.FromSeconds(30));

    public BaseIntegrationTest(IntegrationTestWebAppFactory factory)
    {
        _factory = factory;
        _scope = factory.Services.CreateScope();
        _context = _scope.ServiceProvider.GetRequiredService<RespectDbContext>();
        _client = _factory.CreateClient();
    } 
    
    public async ValueTask InitializeAsync()
    {
        await _factory.ResetDatabaseAsync();

        var userManager = _scope.ServiceProvider.GetRequiredService<UserManager<CustomIdentityUser>>();
        var identityUser = new CustomIdentityUser
        {
            UserName = $"integration-{Guid.NewGuid():N}"
        };

        var result = await userManager.CreateAsync(identityUser);
        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(error => error.Description));
            throw new InvalidOperationException($"Could not create integration test user: {errors}");
        }

        var now = DateTime.UtcNow;
        var profile = new User(now)
        {
            Id = identityUser.Id,
            Username = identityUser.UserName!,
            CreatedById = identityUser.Id,
            LastUpdatedById = identityUser.Id
        };

        await _context.DomainUsers.AddAsync(profile, GetCancellationToken);
        await _context.SaveChangesAsync(GetCancellationToken);
        TestUserId = identityUser.Id;
    }

    public ValueTask DisposeAsync()
    {
        _scope.Dispose();
        _cts.Dispose();
        return ValueTask.CompletedTask;
    }

    protected CancellationToken GetCancellationToken => _cts.Token;
}