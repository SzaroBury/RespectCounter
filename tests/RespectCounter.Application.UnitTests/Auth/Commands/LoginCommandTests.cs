using System.Security;
using Moq;
using RespectCounter.Application.Auth.Commands;
using RespectCounter.Application.Shared.Contracts;
using RespectCounter.Application.Shared.DTOs;

namespace RespectCounter.Application.UnitTests.Auth.Commands;

public class LoginCommandTests
{
    private readonly Mock<IIdentityService> _identityService = new();
    private readonly LoginCommandHandler _handler;

    public LoginCommandTests()
    {
        _handler = new LoginCommandHandler(_identityService.Object);
    }

    [Fact]
    public async Task Handle_WhenCredentialsAreValid_ShouldReturnAuthTokensDTO()
    {
        //Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        var identity = new IdentityDTO(Guid.NewGuid(), "test-user", []);
        var expectedTokens = new AuthTokensDTO(
            "access-token",
            DateTime.UtcNow.AddMinutes(5),
            "refresh-token",
            DateTime.UtcNow.AddDays(7));

        _identityService
            .Setup(x => x.CheckPasswordAsync("test-user", "password"))
            .ReturnsAsync(true);
        _identityService
            .Setup(x => x.FindIdentityAsync("test-user", cancellationToken))
            .ReturnsAsync(identity);
        _identityService
            .Setup(x => x.GenerateAndSetAuthTokensAsync(identity, cancellationToken))
            .ReturnsAsync(expectedTokens);

        //Act
        var result = await _handler.Handle(
            new LoginCommand("test-user", "password"),
            cancellationToken);

        //Assert
        Assert.Equal(expectedTokens, result);
        _identityService.Verify(x => x.FindIdentityAsync("test-user", cancellationToken), Times.Once);
        _identityService.Verify(
            x => x.GenerateAndSetAuthTokensAsync(identity, cancellationToken),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WhenPasswordIsIncorrect_ShouldThrowSecurityException()
    {
        //Arrange
        _identityService
            .Setup(x => x.CheckPasswordAsync("test-user", "wrong-password"))
            .ReturnsAsync(false);

        //Act & Assert
        await Assert.ThrowsAsync<SecurityException>(() =>
            _handler.Handle(
                new LoginCommand("test-user", "wrong-password"),
                TestContext.Current.CancellationToken));

        _identityService.Verify(
            x => x.FindIdentityAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_WhenUserDoesNotExist_ShouldThrowInvalidOperationException()
    {
        //Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        _identityService
            .Setup(x => x.CheckPasswordAsync("missing-user", "password"))
            .ReturnsAsync(true);
        _identityService
            .Setup(x => x.FindIdentityAsync("missing-user", cancellationToken))
            .ReturnsAsync((IdentityDTO?)null);

        //Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _handler.Handle(new LoginCommand("missing-user", "password"), cancellationToken));

        _identityService.Verify(
            x => x.GenerateAndSetAuthTokensAsync(It.IsAny<IdentityDTO>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
