using System;

namespace Farming.Application.DTOs;

public class CropDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public DateTime PlantingDate { get; set; }
    public DateTime? HarvestDate { get; set; }
}