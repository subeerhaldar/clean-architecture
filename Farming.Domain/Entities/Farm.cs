using System.Collections.Generic;

namespace Farming.Domain.Entities;

public class Farm
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Location { get; set; }
    public ICollection<Crop> Crops { get; set; } = new List<Crop>();
}