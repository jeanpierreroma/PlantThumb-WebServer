using PlantThumb.Application.Common.Models;

namespace PlantThumb.Application.Queries;

public class PestListQuery : ListQueryParameters
{
    public Guid? VegetableId { get; set; }
}
