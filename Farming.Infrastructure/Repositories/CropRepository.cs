using System.Threading.Tasks;
using Farming.Domain.Entities;

namespace Farming.Infrastructure.Repositories;

public class CropRepository
{
    // Assuming EF Core context
    // private readonly FarmingDbContext _context;

    public async Task<Crop> GetByIdAsync(int id)
    {
        // return await _context.Crops.FindAsync(id);
        return new Crop { Id = id, Name = "Sample Crop" };
    }

    public async Task AddAsync(Crop crop)
    {
        // _context.Crops.Add(crop);
        // await _context.SaveChangesAsync();
    }
}