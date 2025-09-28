using System.Threading.Tasks;
using Farming.Application.UseCases.Commands;
using Farming.Application.DTOs;

namespace Farming.Application.Interfaces;

public interface ICropService
{
    Task<int> PlantCropAsync(PlantCropCommand command);
    Task<FarmStatusDto> GetFarmStatusAsync(int farmId);
}