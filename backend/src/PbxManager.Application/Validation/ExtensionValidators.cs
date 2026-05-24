using FluentValidation;
using PbxManager.Application.DTOs;

namespace PbxManager.Application.Validation;

public sealed class CreateExtensionRequestValidator : AbstractValidator<CreateExtensionRequest>
{
    public CreateExtensionRequestValidator()
    {
        RuleFor(x => x.ExtensionNumber).NotEmpty().Matches("^[0-9]{2,12}$");
        RuleFor(x => x.Password).NotEmpty().MinimumLength(6).MaximumLength(64);
        RuleFor(x => x.DisplayName).NotEmpty().MaximumLength(128);
    }
}
