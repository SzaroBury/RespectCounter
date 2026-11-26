using Moq;
using RespectCounter.Application.Shared.Contracts;
using RespectCounter.Application.Tag.Commands;
using RespectCounter.Domain.Model;
using DomainActivity = RespectCounter.Domain.Model.Activity;
using DomainTag = RespectCounter.Domain.Model.Tag;

namespace RespectCounter.Application.UnitTests.Tag.Commands;

public class AddTagToActivityCommandTests
{
    private readonly Mock<IReadOnlyRepository> _readOnlyRepository = new();
    private readonly Mock<IActivityRepository> _activityRepository = new();
    private readonly Mock<ITagRepository> _tagRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly AddTagToActivityCommandHandler _handler;
    private readonly User _user = new(DateTime.UtcNow) { Username = "test-user" };
    private readonly DomainActivity _activity;
    private readonly DomainTag _tag = new() { Name = "Sports", Description = "Sports tag" };

    public AddTagToActivityCommandTests()
    {
        _activity = new DomainActivity(_user, DateTime.UtcNow)
        {
            Value = "Test activity",
            PersonId = Guid.NewGuid()
        };

        _readOnlyRepository
            .Setup(x => x.FindByIdAsync<User>(_user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(_user);
        _activityRepository
            .Setup(x => x.FindByIdAsync(_activity.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(_activity);
        _tagRepository
            .Setup(x => x.GetByNameAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((DomainTag)null!);
        _tagRepository
            .Setup(x => x.GetByNameAsync("sports", It.IsAny<CancellationToken>()))
            .ReturnsAsync(_tag);
        _unitOfWork
            .Setup(x => x.CommitAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        _handler = new AddTagToActivityCommandHandler(
            _readOnlyRepository.Object,
            _activityRepository.Object,
            _tagRepository.Object,
            _unitOfWork.Object);
    }

    [Fact]
    public async Task Handle_WhenTagIsAdded_ShouldReturnUpdatedActivityDTO()
    {
        var result = await _handler.Handle(
            new AddTagToActivityCommand(_activity.Id.ToString(), "Sports", _user.Id.ToString()),
            TestContext.Current.CancellationToken);

        Assert.Equal("Sports", result.Tags);
        Assert.Single(_activity.Tags);
        Assert.Same(_tag, _activity.Tags.Single().Tag);
        _tagRepository.Verify(x => x.AddTag(It.IsAny<DomainTag>()), Times.Never);
        _unitOfWork.Verify(x => x.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenActivityDoesNotExist_ShouldThrowInvalidOperationException()
    {
        _activityRepository
            .Setup(x => x.FindByIdAsync(Guid.Empty, It.IsAny<CancellationToken>()))
            .ReturnsAsync((DomainActivity)null!);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _handler.Handle(
                new AddTagToActivityCommand(Guid.Empty.ToString(), "Sports", _user.Id.ToString()),
                TestContext.Current.CancellationToken));

        _unitOfWork.Verify(x => x.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WhenTagIsAlreadyAssociated_ShouldThrowInvalidOperationException()
    {
        _activity.Tags.Add(new ActivityTag(_activity, _tag, _user, DateTime.UtcNow));

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _handler.Handle(
                new AddTagToActivityCommand(_activity.Id.ToString(), "Sports", _user.Id.ToString()),
                TestContext.Current.CancellationToken));

        _unitOfWork.Verify(x => x.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WhenUserDoesNotExist_ShouldThrowInvalidOperationException()
    {
        _readOnlyRepository
            .Setup(x => x.FindByIdAsync<User>(Guid.Empty, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User)null!);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _handler.Handle(
                new AddTagToActivityCommand(_activity.Id.ToString(), "Sports", Guid.Empty.ToString()),
                TestContext.Current.CancellationToken));

        _activityRepository.Verify(
            x => x.FindByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_WhenTagDoesNotExist_ShouldCreateAndAssociateTag()
    {
        var result = await _handler.Handle(
            new AddTagToActivityCommand(_activity.Id.ToString(), "New tag", _user.Id.ToString()),
            TestContext.Current.CancellationToken);

        Assert.Equal("New tag", result.Tags);
        _tagRepository.Verify(
            x => x.AddTag(It.Is<DomainTag>(tag => tag.Name == "New tag")),
            Times.Once);
        _unitOfWork.Verify(x => x.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
