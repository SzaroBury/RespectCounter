using Moq;
using RespectCounter.Application.Auth.Commands;
using RespectCounter.Application.Shared.Contracts;
using RespectCounter.Application.Shared.DTOs;

namespace RespectCounter.Application.UnitTests.Auth.Commands;

public class RegisterCommandTests
{
    private readonly Mock<IIdentityService> _identityService = new();
    private readonly RegisterCommandHandler _handler;

    public RegisterCommandTests()
    {
        _handler = new RegisterCommandHandler(_identityService.Object);
    }

    [Fact]
    public async Task Handle_WhenRegistrationIsSuccessful_ShouldReturnAuthTokensDTO()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        const string email = "test@example.com";
        const string username = "test-user";
        const string password = "password123";
        var identity = new IdentityDTO(Guid.NewGuid(), username, []);
        var expectedTokens = new AuthTokensDTO(
            "access-token",
            DateTime.UtcNow.AddMinutes(5),
            "refresh-token",
            DateTime.UtcNow.AddDays(7));

        _identityService
            .Setup(x => x.CreateAsync(username, password, email))
            .ReturnsAsync(identity);
        _identityService
            .Setup(x => x.GenerateAndSetAuthTokensAsync(identity, cancellationToken))
            .ReturnsAsync(expectedTokens);

        var result = await _handler.Handle(
            new RegisterCommand(email, username, password, password),
            cancellationToken);

        Assert.Equal(expectedTokens, result);
        _identityService.Verify(x => x.CreateAsync(username, password, email), Times.Once);
        _identityService.Verify(
            x => x.GenerateAndSetAuthTokensAsync(identity, cancellationToken),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WhenIdentityCreationFails_ShouldPropagateException()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var creationException = new InvalidOperationException("Identity creation failed.");
        _identityService
            .Setup(x => x.CreateAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string?>()))
            .ThrowsAsync(creationException);

        var thrownException = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _handler.Handle(
                new RegisterCommand(
                    "test@example.com",
                    "test-user",
                    "password123",
                    "password123"),
                cancellationToken));

        Assert.Same(creationException, thrownException);
        _identityService.Verify(
            x => x.GenerateAndSetAuthTokensAsync(
                It.IsAny<IdentityDTO>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
