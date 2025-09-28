using System.Collections.Generic;

namespace Farming.Application.DTOs;

public class FarmStatusDto
{
    public int FarmId { get; set; }
    public string Name { get; set; }
    public string Location { get; set; }
    public List<CropDto> Crops { get; set; } = new List<CropDto>();
}