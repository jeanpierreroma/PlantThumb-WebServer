using FluentValidation;
using PlantThumb.Application.DTOs.Pests;

namespace PlantThumb.Application.Validation.Pests;

public class CreatePestDtoValidator : AbstractValidator<CreatePestDto>
{
    public CreatePestDtoValidator()
    {
        RuleFor(x => x.VegetableId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).NotEmpty();
        RuleFor(x => x.Symptoms).NotEmpty();
        RuleFor(x => x.Treatment).NotEmpty();
        RuleFor(x => x.Photo).NotEmpty().MaximumLength(2048);
    }
}
