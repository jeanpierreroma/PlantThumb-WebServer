using FluentValidation;
using PlantThumb.Application.DTOs.Vegetables;

namespace PlantThumb.Application.Validation.Vegetables;

public class VegetableDtoValidatorBase<T> : AbstractValidator<T> where T : CreateVegetableDto
{
    public VegetableDtoValidatorBase()
    {
        RuleFor(x => x.VegetableCode).NotEmpty().MaximumLength(50);
        RuleFor(x => x.CatalogId).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).NotEmpty();
        RuleFor(x => x.ThumbnailImage).NotEmpty().MaximumLength(2048);
        RuleFor(x => x.SeedDepth).NotEmpty().MaximumLength(100);
        RuleFor(x => x.GerminationSoilTemp).NotEmpty().MaximumLength(100);
        RuleFor(x => x.DaysToGermination).GreaterThanOrEqualTo(0);
        RuleFor(x => x.SowIndoors).NotEmpty().MaximumLength(200);
        RuleFor(x => x.SowOutdoors).NotEmpty().MaximumLength(200);
        RuleFor(x => x.PhRange).NotEmpty().MaximumLength(100);
        RuleFor(x => x.GrowingSoilTemp).NotEmpty().MaximumLength(100);
        RuleFor(x => x.SpacingBeds).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Watering).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Light).NotEmpty().MaximumLength(100);
        RuleFor(x => x.GoodCompanions).NotEmpty();
        RuleFor(x => x.BadCompanions).NotEmpty();
        RuleFor(x => x.GrowingDescription).NotEmpty();
        RuleFor(x => x.HarvestDescription).NotEmpty();
        RuleFor(x => x.Season).NotEmpty().MaximumLength(200);
        RuleFor(x => x.DaysToHarvestSeeds).GreaterThanOrEqualTo(0);
        RuleFor(x => x.DaysToHarvestSeedlings).GreaterThanOrEqualTo(0);
        RuleFor(x => x.HealthBenefits).NotEmpty();
        RuleForEach(x => x.Pests).SetValidator(new VegetablePestWriteDtoValidator());
    }
}
