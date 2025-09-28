using System.Threading.Tasks;
using Farming.Domain.Entities;

namespace Farming.Infrastructure.Repositories;

public class FarmRepository
{
    public async Task<Farm> GetByIdAsync(int id)
    {
        // return await _context.Farms.FindAsync(id);
        return new Farm { Id = id, Name = "Sample Farm" };
    }

    public async Task AddAsync(Farm farm)
    {
        // _context.Farms.Add(farm);
        // await _context.SaveChangesAsync();
    }
}