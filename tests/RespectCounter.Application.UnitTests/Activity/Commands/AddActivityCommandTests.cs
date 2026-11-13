using Moq;
using RespectCounter.Domain.Model;
using RespectCounter.Application.Activity.Commands;
using RespectCounter.Application.Shared.DTOs;
using RespectCounter.Application.Shared.Contracts;

namespace RespectCounter.Application.UnitTests.Activity.Commands;

public class AddActivityCommandTests
{
    private readonly Mock<IReadOnlyRepository> _mockReadOnlyRepository = new();
    private readonly Mock<ITagRepository> _mockTagRepository = new();
    private readonly Mock<IActivityRepository> _mockActivityRepository = new();
    private readonly Mock<IUnitOfWork> _mockUnitOfWork = new();
    private readonly AddActivityCommandHandler _handler;

    private readonly User _testUser;
    private readonly Domain.Model.Person _testPerson;
    private readonly List<Domain.Model.Tag> _tags = [];

    public AddActivityCommandTests()
    {
        _testUser = new(DateTime.UtcNow);
        _testPerson = new(_testUser, DateTime.UtcNow)
        {
            FirstName = "Test FirstName",
            LastName = "Test LastName",
        };
        var sportTag = new Domain.Model.Tag(_testUser, DateTime.UtcNow)
        {
            Name = "Sport",
            Description = "Sport Tag Description"
        };
        _tags.Add(sportTag);
        var politicsTag = new Domain.Model.Tag(_testUser, DateTime.UtcNow)
        {
            Name = "Politics",
            Description = "Politics Tag Description"
        };
        _tags.Add(politicsTag);

        _mockReadOnlyRepository
            .Setup(m => m.FindByIdAsync<User>(_testUser.Id, CancellationToken.None))
            .ReturnsAsync(_testUser);
        _mockReadOnlyRepository
            .Setup(m => m.FindByIdAsync<Domain.Model.Person>(_testPerson.Id, CancellationToken.None))
            .ReturnsAsync(_testPerson);
        _mockTagRepository
            .Setup(m => m.GetByNamesWithoutTrackingAsync(new List<string>() {"sport"}, CancellationToken.None))
            .ReturnsAsync([sportTag]);
        _mockTagRepository
            .Setup(m => m.GetByNamesWithoutTrackingAsync(new List<string>() {"sport", "politics"}, CancellationToken.None))
            .ReturnsAsync(_tags);
        _mockTagRepository
            .Setup(m => m.GetByNamesWithoutTrackingAsync(new List<string>() {"sport", "newtag"}, CancellationToken.None))
            .ReturnsAsync([sportTag]);

        _handler = new(
            _mockReadOnlyRepository.Object, 
            _mockTagRepository.Object, 
            _mockActivityRepository.Object, 
            _mockUnitOfWork.Object
        );
    }

    [Fact]
    public async Task Handle_WhenCorrectInput_ShouldReturnActivityDTO()
    {
        //ARRANGE
        var command = new AddActivityCommand(
            _testPerson.Id.ToString(),
            "Test Value",
            "Test Desc",
            "Test Location",
            "2025-11-01T21:37:00.000Z",
            "Test Source",
            1,
            ["Sport"],
            _testUser.Id.ToString()
        );

        //ACT
        var result = await _handler.Handle(command, CancellationToken.None);

        //ASSERT
        Assert.NotNull(result);
        Assert.IsType<ActivityDTO>(result);
        _mockReadOnlyRepository.Verify(m => m.FindByIdAsync<User>(_testUser.Id, CancellationToken.None), Times.Once);
        _mockReadOnlyRepository.Verify(m => m.FindByIdAsync<Domain.Model.Person>(_testPerson.Id, CancellationToken.None), Times.Once);
        _mockTagRepository.Verify(m => m.GetByNamesWithoutTrackingAsync(new List<string>() {"sport"}, CancellationToken.None), Times.Once);
        _mockTagRepository.Verify(m => m.AddTag(It.IsAny<Domain.Model.Tag>()), Times.Never);
        _mockActivityRepository.Verify(m => m.Add(It.IsAny<Domain.Model.Activity>()), Times.Once);
        _mockUnitOfWork.Verify(m => m.CommitAsync(CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenEmptyOptionalParameters_ShouldReturnActivityDTO()
    {
        //ARRANGE
        var command = new AddActivityCommand(
            _testPerson.Id.ToString(),
            "Test Value",
            "",
            "",
            "",
            "Test Source",
            1,
            ["Sport"],
            _testUser.Id.ToString()
        );

        //ACT
        var result = await _handler.Handle(command, CancellationToken.None);

        //ASSERT
        Assert.NotNull(result);
        Assert.IsType<ActivityDTO>(result);
        _mockReadOnlyRepository.Verify(m => m.FindByIdAsync<User>(_testUser.Id, CancellationToken.None), Times.Once);
        _mockReadOnlyRepository.Verify(m => m.FindByIdAsync<Domain.Model.Person>(_testPerson.Id, CancellationToken.None), Times.Once);
        _mockTagRepository.Verify(m => m.GetByNamesWithoutTrackingAsync(new List<string>() {"sport"}, CancellationToken.None), Times.Once);
        _mockTagRepository.Verify(m => m.AddTag(It.IsAny<Domain.Model.Tag>()), Times.Never);
        _mockActivityRepository.Verify(m => m.Add(It.IsAny<Domain.Model.Activity>()), Times.Once);
        _mockUnitOfWork.Verify(m => m.CommitAsync(CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenCorrectInputAndNewTag_ShouldReturnActivityDTOWithNewTag()
    {
        //ARRANGE
        var command = new AddActivityCommand(
            _testPerson.Id.ToString(),
            "Test Value",
            "Test Desc",
            "Test Location",
            "2025-11-01T21:37:00.000Z",
            "Test Source",
            1,
            ["sport", "newTag"],
            _testUser.Id.ToString()
        );

        //ACT
        var result = await _handler.Handle(command, CancellationToken.None);

        //ASSERT
        Assert.NotNull(result);
        Assert.IsType<ActivityDTO>(result);

        _mockReadOnlyRepository.Verify(m => m.FindByIdAsync<User>(_testUser.Id, CancellationToken.None), Times.Once);
        _mockReadOnlyRepository.Verify(m => m.FindByIdAsync<Domain.Model.Person>(_testPerson.Id, CancellationToken.None), Times.Once);
        _mockReadOnlyRepository.Verify(m => m.FindByIdAsync<User>(_testUser.Id, CancellationToken.None), Times.Once);
        _mockReadOnlyRepository.Verify(m => m.FindByIdAsync<Domain.Model.Person>(_testPerson.Id, CancellationToken.None), Times.Once);
        _mockTagRepository.Verify(m => m.GetByNamesWithoutTrackingAsync(new List<string>() {"sport", "newtag"}, CancellationToken.None), Times.Once);
        _mockTagRepository.Verify(m => m.AddTag(It.IsAny<Domain.Model.Tag>()), Times.Once);
        _mockActivityRepository.Verify(m => m.Add(It.IsAny<Domain.Model.Activity>()), Times.Once);
        _mockUnitOfWork.Verify(m => m.CommitAsync(CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenPersonNotFound_ShouldThrowInvalidOperationException()
    {
        //ARRANGE
        var command = new AddActivityCommand(
            Guid.Empty.ToString(),
            "Test Value",
            "Test Desc",
            "Test Location",
            "2025-11-01T21:37:00.000Z",
            "Test Source",
            1,
            ["Sport"],
            _testUser.Id.ToString()
        );

        //ACT
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _handler.Handle(command, CancellationToken.None));

        //ASSERT
        Assert.Equal($"The Person with ID {Guid.Empty} was not found in the system, despite the previous validation check.", exception.Message);
    }

    [Fact]
    public async Task Handle_WhenUserNotFound_ShouldThrowInvalidOperationException()
    {
        //ARRANGE
        var command = new AddActivityCommand(
            _testPerson.Id.ToString(),
            "Test Value",
            "Test Desc",
            "Test Location",
            "2025-11-01T21:37:00.000Z",
            "Test Source",
            1,
            ["Sport"],
            Guid.Empty.ToString()
        );

        //ACT
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _handler.Handle(command, CancellationToken.None));

        //ASSERT
        Assert.Equal($"The User with ID {Guid.Empty} was not found in the system, despite the previous validation check.", exception.Message);
    }
}