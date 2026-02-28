using FluentValidation;
using PlantThumb.Application.DTOs.Vegetables;

namespace PlantThumb.Application.Validation.Vegetables;

public class VegetablePestWriteDtoValidator : AbstractValidator<VegetablePestWriteDto>
{
    public VegetablePestWriteDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).NotEmpty();
        RuleFor(x => x.Symptoms).NotEmpty();
        RuleFor(x => x.Treatment).NotEmpty();
        RuleFor(x => x.Photo).NotEmpty().MaximumLength(2048);
    }
}
