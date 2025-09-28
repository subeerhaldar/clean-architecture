using MediatR;

namespace Farming.Application.UseCases.Queries;

public class GetFarmStatusQuery : IRequest<FarmStatusDto>
{
    public int FarmId { get; set; }
}