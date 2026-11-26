using System.Globalization;
using FluentValidation;
using RespectCounter.Application.Person.Commands;
using RespectCounter.Application.Shared.Contracts;
using RespectCounter.Application.Shared.Extensions;

namespace RespectCounter.Application.Person.Validators;

public class UpdatePersonCommandValidator : AbstractValidator<UpdatePersonCommand>
{
    public UpdatePersonCommandValidator(IReadOnlyRepository repo, IIdentityService identityService)
    {
        RuleFor(x => x.PersonId)
            .NotEmpty().WithMessage("PersonId is required.")
            .MustBeAValidGuid()
            .MustBeAnExistingEntityAsync<UpdatePersonCommand, Domain.Model.Person>(repo);

        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("The first name is required.")
            .MaximumLength(50).WithMessage("First name cannot exceed 50 characters.");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("The last name is required.")
            .MaximumLength(50).WithMessage("Last name cannot exceed 50 characters.");

        RuleFor(x => x.NickName)
            .MaximumLength(50).WithMessage("Nickname cannot exceed 50 characters.");

        RuleFor(x => x.Profession)
            .NotEmpty().WithMessage("The profession is required.")
            .MaximumLength(100).WithMessage("Profession cannot exceed 100 characters.");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters.");

        RuleFor(x => x.Nationality)
            .NotEmpty().WithMessage("Nationality is required.")
            .MaximumLength(50).WithMessage("Nationality cannot exceed 50 characters.");

        RuleFor(x => x.Tags)
            .NotEmpty().WithMessage("At least one tag is required.");

        RuleFor(x => x.Birthday)
            .MustBeAValidDateOnly()
            .When(x => !string.IsNullOrWhiteSpace(x.Birthday));

        RuleFor(x => x.DeathDate)
            .MustBeAValidDateOnly()
            .When(x => !string.IsNullOrWhiteSpace(x.DeathDate));

        RuleFor(x => x.DeathDate)
            .Must((command, deathDate) => DateAfterBirthday(command.Birthday, deathDate))
            .When(x =>
                !string.IsNullOrWhiteSpace(x.Birthday) &&
                !string.IsNullOrWhiteSpace(x.DeathDate))
            .WithMessage("The Death Date cannot be before the Birthday.");

        RuleFor(x => x.UserId)
            .MustBeAValidGuid()
            .MustBeAnExistingUserAsync(repo, identityService);
    }

    private bool DateAfterBirthday(string? birthday, string? deathDate)
    {
        if (!DateOnly.TryParseExact(
                birthday,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var birthdayDate) ||
            !DateOnly.TryParseExact(
                deathDate,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var deathDateValue))
        {
            return false;
        }

        return deathDateValue >= birthdayDate;
    }
}