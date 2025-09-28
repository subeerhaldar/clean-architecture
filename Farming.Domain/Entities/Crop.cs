using System;

namespace Farming.Domain.Entities;

public class Crop
{
    public int Id { get; set; }
    public string Name { get; set; }
    public DateTime PlantingDate { get; set; }
    public DateTime? HarvestDate { get; set; }
    public int FarmId { get; set; }
    public Farm Farm { get; set; }
}