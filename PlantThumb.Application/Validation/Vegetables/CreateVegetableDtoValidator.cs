using FluentValidation;
using PlantThumb.Application.DTOs.Vegetables;

namespace PlantThumb.Application.Validation.Vegetables;

public class CreateVegetableDtoValidator : AbstractValidator<CreateVegetableDto>
{
    public CreateVegetableDtoValidator()
    {
        Include(new VegetableDtoValidatorBase<CreateVegetableDto>());
    }
}
