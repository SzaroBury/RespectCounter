using FluentValidation;
using MediatR;
using RespectCounter.Application.Shared.Behaviors;

namespace RespectCounter.Application.UnitTests.Shared.Behaviors;

public class ValidationBehaviorTests
{
    [Fact]
    public async Task Handle_WhenNoValidatorReportsErrors_ShouldCallNextAndReturnResult()
    {
        var validator = new InlineValidator<TestRequest>();
        validator.RuleFor(x => x.Value).NotEmpty();
        var behavior = new ValidationBehavior<TestRequest, string>([validator]);
        var nextCalled = false;
        RequestHandlerDelegate<string> next = _ =>
        {
            nextCalled = true;
            return Task.FromResult("handled");
        };

        var result = await behavior.Handle(
            new TestRequest("valid"),
            next,
            TestContext.Current.CancellationToken);

        Assert.True(nextCalled);
        Assert.Equal("handled", result);
    }

    [Fact]
    public async Task Handle_WhenValidatorReportsErrors_ShouldThrowValidationException()
    {
        var validator = new InlineValidator<TestRequest>();
        validator.RuleFor(x => x.Value).NotEmpty();
        var behavior = new ValidationBehavior<TestRequest, string>([validator]);
        var nextCalled = false;
        RequestHandlerDelegate<string> next = _ =>
        {
            nextCalled = true;
            return Task.FromResult("handled");
        };

        var exception = await Assert.ThrowsAsync<ValidationException>(() =>
            behavior.Handle(
                new TestRequest(""),
                next,
                TestContext.Current.CancellationToken));

        Assert.False(nextCalled);
        Assert.Contains(exception.Errors, error => error.PropertyName == nameof(TestRequest.Value));
    }

    private sealed record TestRequest(string Value) : IRequest<string>;
}
