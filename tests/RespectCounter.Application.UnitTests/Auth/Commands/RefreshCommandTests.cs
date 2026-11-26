using Moq;
using RespectCounter.Application.Auth.Commands;
using RespectCounter.Application.Shared.Contracts;
using RespectCounter.Application.Shared.DTOs;

namespace RespectCounter.Application.UnitTests.Auth.Commands;

public class RefreshCommandTests
{
    private readonly Mock<IIdentityService> _identityService = new();
    private readonly RefreshCommandHandler _handler;

    public RefreshCommandTests()
    {
        _handler = new RefreshCommandHandler(_identityService.Object);
    }

    [Fact]
    public async Task Handle_WhenRefreshTokenIsValid_ShouldReturnNewAuthTokensDTO()
    {
        //Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        const string refreshToken = "valid-refresh-token";
        var identity = new IdentityDTO(Guid.NewGuid(), "test-user", []);
        var expectedTokens = new AuthTokensDTO(
            "new-access-token",
            DateTime.UtcNow.AddMinutes(5),
            "new-refresh-token",
            DateTime.UtcNow.AddDays(7));

        _identityService
            .Setup(x => x.FindIdentityByRefreshTokenAsync(refreshToken, cancellationToken))
            .ReturnsAsync(identity);
        _identityService
            .Setup(x => x.GenerateAndSetAuthTokensAsync(identity, cancellationToken))
            .ReturnsAsync(expectedTokens);

        //Act
        var result = await _handler.Handle(
            new RefreshCommand(refreshToken),
            cancellationToken);

        //Assert
        Assert.Equal(expectedTokens, result);
        _identityService.Verify(
            x => x.GenerateAndSetAuthTokensAsync(identity, cancellationToken),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WhenRefreshTokenIsInvalid_ShouldThrowUnauthorizedAccessException()
    {
        //Arrange
        const string refreshToken = "invalid-refresh-token";
        _identityService
            .Setup(x => x.FindIdentityByRefreshTokenAsync(
                refreshToken,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((IdentityDTO?)null);

        //Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            _handler.Handle(
                new RefreshCommand(refreshToken),
                TestContext.Current.CancellationToken));

        _identityService.Verify(
            x => x.GenerateAndSetAuthTokensAsync(
                It.IsAny<IdentityDTO>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
