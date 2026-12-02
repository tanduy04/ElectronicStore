using ElectronicStore.Application.Common.Behaviors;
using FluentValidation;

namespace ElectronicStore.Application.UnitTests.Common;

public class ValidationBehaviorTests
{
    private sealed record CreateThing(string Name);

    private sealed class CreateThingValidator : AbstractValidator<CreateThing>
    {
        public CreateThingValidator() => RuleFor(x => x.Name).NotEmpty();
    }

    private static ValidationBehavior<CreateThing, string> Behavior() => new([new CreateThingValidator()]);

    [Fact]
    public async Task Valid_request_reaches_the_handler()
    {
        var response = await Behavior().Handle(new CreateThing("TV"), () => Task.FromResult("handled"), CancellationToken.None);

        Assert.Equal("handled", response);
    }

    [Fact]
    public async Task Invalid_request_throws_before_the_handler_runs()
    {
        var handlerRan = false;

        var error = await Assert.ThrowsAsync<ValidationException>(() => Behavior().Handle(
            new CreateThing(""),
            () => { handlerRan = true; return Task.FromResult("handled"); },
            CancellationToken.None));

        Assert.False(handlerRan);
        Assert.Contains(error.Errors, failure => failure.PropertyName == nameof(CreateThing.Name));
    }
}
