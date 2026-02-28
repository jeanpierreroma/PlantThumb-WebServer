using FluentValidation;
using PlantThumb.Application.DTOs.Vegetables;

namespace PlantThumb.Application.Validation.Vegetables;

public class UpdateVegetableDtoValidator : AbstractValidator<UpdateVegetableDto>
{
    public UpdateVegetableDtoValidator()
    {
        Include(new VegetableDtoValidatorBase<UpdateVegetableDto>());
    }
}
