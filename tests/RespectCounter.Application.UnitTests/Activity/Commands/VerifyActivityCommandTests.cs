using Moq;
using RespectCounter.Domain.Model;
using RespectCounter.Application.Activity.Commands;
using RespectCounter.Application.Shared.DTOs;
using RespectCounter.Application.Shared.Contracts;

namespace RespectCounter.Application.UnitTests.Activity.Commands;

public class VerifyHideActivityCommandTests
{
    private readonly Mock<IReadOnlyRepository> _mockRORepository = new();
    private readonly Mock<IActivityRepository> _mockActivityRepository = new();
    private readonly Mock<IUnitOfWork> _mockUnitOfWork = new();
    private readonly VerifyActivityCommandHandler _handler;

    private readonly Domain.Model.Activity _testActivity;
    private readonly User _testUser;

    public VerifyHideActivityCommandTests()
    {
        _testUser = new User(DateTime.UtcNow);
        _testActivity = new Domain.Model.Activity(_testUser, DateTime.UtcNow);

        _mockRORepository
            .Setup(m => m.FindByIdAsync<User>(_testUser.Id, CancellationToken.None))
            .ReturnsAsync(_testUser);
        _mockActivityRepository
            .Setup(m => m.FindByIdAsync(_testActivity.Id, CancellationToken.None))
            .ReturnsAsync(_testActivity);

        _handler = new(_mockRORepository.Object, _mockActivityRepository.Object, _mockUnitOfWork.Object);
    }

    [Fact]
    public async Task Handle_WhenSuccessfulVerification_ShouldReturnActivityDTO_()
    {
        //ARRANGE
        var command = new VerifyActivityCommand(_testActivity.Id.ToString(), _testUser.Id.ToString());

        //ACT
        var result = await _handler.Handle(command, CancellationToken.None);

        //ASSERT
        Assert.NotNull(result);
        Assert.IsType<ActivityDTO>(result);
        _mockRORepository.Verify(m => m.FindByIdAsync<User>(_testUser.Id, CancellationToken.None), Times.Once);
        _mockActivityRepository.Verify(m => m.FindByIdAsync(_testActivity.Id, CancellationToken.None), Times.Once);
        _mockUnitOfWork.Verify(m => m.CommitAsync(CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenUserNotFound_ShouldThrowInvalidOperationException()
    {
        //ARRANGE
        var command = new VerifyActivityCommand(_testActivity.Id.ToString(), Guid.Empty.ToString());

        //ACT & ASSERT
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>_handler.Handle(command, CancellationToken.None));
        Assert.Equal($"The User with ID {Guid.Empty} was not found in the system, despite the previous validation check.", exception.Message);
        _mockUnitOfWork.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WhenActivityNotFound_ShouldThrowKeyNotFoundException()
    {
        //ARRANGE
        var command = new VerifyActivityCommand(Guid.Empty.ToString(), _testUser.Id.ToString());

        //ACT & ASSERT
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>_handler.Handle(command, CancellationToken.None));
        Assert.Equal($"The Activity with ID {Guid.Empty} was not found in the system, despite the previous validation check.", exception.Message);
        _mockUnitOfWork.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);      
    }
}