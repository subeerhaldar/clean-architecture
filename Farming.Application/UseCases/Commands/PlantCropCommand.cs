using MediatR;

namespace Farming.Application.UseCases.Commands;

public class PlantCropCommand : IRequest<int>
{
    public string Name { get; set; }
    public int FarmId { get; set; }
    public DateTime PlantingDate { get; set; }
}