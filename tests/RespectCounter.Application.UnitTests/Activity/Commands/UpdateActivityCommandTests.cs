using Moq;
using RespectCounter.Domain.Model;
using RespectCounter.Domain.Enums;
using RespectCounter.Application.Activity.Commands;
using RespectCounter.Application.Shared.DTOs;
using RespectCounter.Application.Shared.Contracts;

namespace RespectCounter.Application.UnitTests.Activity.Commands;

public class UpdateActivityCommandTests
{
    private readonly Mock<IReadOnlyRepository> _mockRORepository = new();
    private readonly Mock<IActivityRepository> _mockActivityRepository = new();
    private readonly Mock<ITagRepository> _mockTagRepository = new();
    private readonly Mock<IUnitOfWork> _mockUnitOfWork = new();
    private readonly UpdateActivityCommandHandler _handler;

    private readonly Domain.Model.Activity _testActivity;
    private readonly User _testUser;
    private readonly Domain.Model.Person _testPerson;
    private readonly List<Domain.Model.Tag> _tags = [];

    public UpdateActivityCommandTests()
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
        _testActivity = new(_testUser, DateTime.UtcNow)
        {
            Person = _testPerson,
            Value = "Test Value",
            Description = "Test Desc",
            Location = "Test Location",
            OccurredAt = DateTime.Parse("2025-11-01T21:37:00.000Z"),
            Source = "Test Source",
            Type = (ActivityType)1,
            Tags = []
        };
        _testActivity.Tags.Add(new(_testActivity, sportTag, _testUser, DateTime.UtcNow));
        _testActivity.Tags.Add(new(_testActivity, politicsTag, _testUser, DateTime.UtcNow));

        _mockRORepository
            .Setup(m => m.FindByIdAsync<User>(_testUser.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(_testUser);
        _mockRORepository
            .Setup(m => m.ExistsAsync<Domain.Model.Person>(_testPerson.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _mockActivityRepository
            .Setup(m => m.FindByIdAsync(_testActivity.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(_testActivity);
        _mockTagRepository
            .Setup(m => m.GetByNamesWithoutTrackingAsync(
                It.Is<IEnumerable<string>>(tagList => tagList.Contains("sport") && tagList.Contains("politics")), 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(_tags);

        _handler = new(
            _mockRORepository.Object, 
            _mockActivityRepository.Object, 
            _mockTagRepository.Object, 
            _mockUnitOfWork.Object
        );
    }

    [Fact]
    public async Task Handle_WhenCorrectInput_ShouldReturnActivityDTO_()
    {
        //ARRANGE
        var command = new UpdateActivityCommand(
            _testActivity.Id.ToString(),
            _testPerson.Id.ToString(),
            "Test Value",
            "Test Desc",
            "Test Location",
            "2025-11-01T21:37:00.000Z",
            "Test Source",
            1,
            ["Sport", "Politics"],
            _testUser.Id.ToString()
        );

        //ACT
        var result = await _handler.Handle(command, CancellationToken.None);

        //ASSERT
        Assert.NotNull(result);
        Assert.IsType<ActivityDTO>(result);
        _mockRORepository.Verify(
            m => m.FindByIdAsync<User>(_testUser.Id, CancellationToken.None), 
            Times.Once
        );
        _mockRORepository.Verify(
            m => m.ExistsAsync<Domain.Model.Person>(_testPerson.Id, CancellationToken.None), 
            Times.Once
        );
        _mockActivityRepository.Verify(
            m => m.FindByIdAsync(_testActivity.Id, CancellationToken.None), 
            Times.Once
        );
        _mockTagRepository.Verify(
            m => m.GetByNamesWithoutTrackingAsync(new List<string>() {"sport", "politics"}, CancellationToken.None), 
            Times.Once
        );
        _mockTagRepository.Verify(
            m => m.AddTag(It.IsAny<Domain.Model.Tag>()), 
            Times.Never
        );
        _mockUnitOfWork.Verify(
            m => m.CommitAsync(CancellationToken.None), 
            Times.Once
        );
    }

    [Fact]
    public async Task Handle_WhenEmptyOptionalParameters_ShouldReturnActivityDTO()
    {
        //ARRANGE
        var command = new UpdateActivityCommand(
            _testActivity.Id.ToString(),
            _testPerson.Id.ToString(),
            "Test Value",
            "",
            "",
            "",
            "Test Source",
            1,
            ["Sport", "Politics"],
            _testUser.Id.ToString()
        );

        //ACT
        var result = await _handler.Handle(command, CancellationToken.None);

        //ASSERT
        Assert.NotNull(result);
        Assert.IsType<ActivityDTO>(result);
        _mockRORepository.Verify(
            m => m.FindByIdAsync<User>(_testUser.Id, CancellationToken.None), 
            Times.Once
        );
        _mockRORepository.Verify(
            m => m.ExistsAsync<Domain.Model.Person>(_testPerson.Id, CancellationToken.None), 
            Times.Once
        );
        _mockActivityRepository.Verify(
            m => m.FindByIdAsync(_testActivity.Id, CancellationToken.None), 
            Times.Once
        );
        _mockTagRepository.Verify(
            m => m.GetByNamesWithoutTrackingAsync(new List<string>() {"sport", "politics"}, CancellationToken.None), 
            Times.Once
        );
        _mockTagRepository.Verify(
            m => m.AddTag(It.IsAny<Domain.Model.Tag>()), 
            Times.Never
        );
        _mockUnitOfWork.Verify(
            m => m.CommitAsync(CancellationToken.None), 
            Times.Once
        );
    }

    [Fact]
    public async Task Handle_WhenCorrectValuesAndNewTag_ShouldTryToAddTagAndReturnActivityDTO()
    {
        //ARRANGE
        var command = new UpdateActivityCommand(
            _testActivity.Id.ToString(),
            _testPerson.Id.ToString(),
            "Test Value",
            "Test Desc",
            "Test Location",
            "2025-11-01T21:37:00.000Z",
            "Test Source",
            1,
            ["Sport", "Politics", "NewTag"],
            _testUser.Id.ToString()
        );

        //ACT
        var result = await _handler.Handle(command, CancellationToken.None);

        //ASSERT
        Assert.NotNull(result);
        Assert.IsType<ActivityDTO>(result);
        _mockRORepository.Verify(
            m => m.FindByIdAsync<User>(_testUser.Id, CancellationToken.None), 
            Times.Once
        );
        _mockRORepository.Verify(
            m => m.ExistsAsync<Domain.Model.Person>(_testPerson.Id, CancellationToken.None), 
            Times.Once
        );
        _mockActivityRepository.Verify(
            m => m.FindByIdAsync(_testActivity.Id, CancellationToken.None), 
            Times.Once
        );
        _mockTagRepository.Verify(
            m => m.GetByNamesWithoutTrackingAsync(
                new List<string> { "sport", "politics", "newtag" }, 
                CancellationToken.None
            ), 
            Times.Once
        );
        _mockTagRepository.Verify(
            m => m.AddTag(
                It.Is<Domain.Model.Tag>(t => t.Name == "NewTag")
            ), 
            Times.Once
        );
        _mockUnitOfWork.Verify(
            m => m.CommitAsync(CancellationToken.None), 
            Times.Once
        );
    }

    [Fact]
    public async Task Handle_WhenPersonNotFound_ShouldThrowInvalidOperationException()
    {
        //ARRANGE
        var command = new UpdateActivityCommand(
            _testActivity.Id.ToString(),
            Guid.Empty.ToString(),
            "Test Value",
            "Test Desc",
            "Test Location",
            "2025-11-01T21:37:00.000Z",
            "Test Source",
            1,
            ["Sport", "Politics"],
            _testUser.Id.ToString()
        );

        //ACT
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _handler.Handle(command, CancellationToken.None));

        //ASSERT
        Assert.Equal($"The Person with ID {Guid.Empty} does not exist in the system, despite the previous validation check.", exception.Message);
    }

    [Fact]
    public async Task Handle_WhenUserNotFound_ShouldThrowInvalidOperationException()
    {
        //ARRANGE
        var command = new UpdateActivityCommand(
            _testActivity.Id.ToString(),
            _testPerson.Id.ToString(),
            "Test Value",
            "Test Desc",
            "Test Location",
            "2025-11-01T21:37:00.000Z",
            "Test Source",
            1,
            ["Sport", "Politics"],
            Guid.Empty.ToString()
        );

        //ACT
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _handler.Handle(command, CancellationToken.None));

        //ASSERT
        Assert.Equal($"The User with ID {Guid.Empty} was not found in the system, despite the previous validation check.", exception.Message);
    }
}