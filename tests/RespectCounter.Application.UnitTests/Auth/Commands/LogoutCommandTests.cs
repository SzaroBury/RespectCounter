using Moq;
using RespectCounter.Application.Auth.Commands;
using RespectCounter.Application.Shared.Contracts;

namespace RespectCounter.Application.UnitTests.Auth.Commands;

public class LogoutCommandTests
{
    private readonly Mock<IIdentityService> _identityService = new();
    private readonly LogoutCommandHandler _handler;

    public LogoutCommandTests()
    {
        _handler = new LogoutCommandHandler(_identityService.Object);
    }

    [Fact]
    public async Task Handle_WhenUserExists_ShouldCompleteLogout()
    {
        //Arrange
        var userId = Guid.NewGuid();

        //Act
        await _handler.Handle(
            new LogoutCommand(userId.ToString()),
            TestContext.Current.CancellationToken);

        //Assert
        _identityService.Verify(
            x => x.SetRefreshTokenAsync(userId, null, null),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WhenUserIdIsInvalid_ShouldThrowFormatException()
    {
        //Act & Assert
        await Assert.ThrowsAsync<FormatException>(() =>
            _handler.Handle(
                new LogoutCommand("not-a-guid"),
                TestContext.Current.CancellationToken));

        //Assert
        _identityService.Verify(
            x => x.SetRefreshTokenAsync(It.IsAny<Guid>(), It.IsAny<string?>(), It.IsAny<DateTime?>()),
            Times.Never);
    }
}
