using Microsoft.EntityFrameworkCore;
using MottuRental.Domain.Entities;
using MottuRental.Domain.Repositories;
using MottuRental.Infrastructure.Context;

namespace MottuRental.Infrastructure.Repositories;

public class MotorcycleRepository(ApplicationDbContext context) : IMotorcycleRepository
{
    public async Task AddAsync(Motorcycle motorcycle)
    {
        await context.Motorcycles.AddAsync(motorcycle);
        await context.SaveChangesAsync();
    }

    public async Task<bool> ExistsPlateAsync(string plate)
    {
        return await context.Motorcycles.AnyAsync(x => x.LicensePlate == plate);
    }

    public async Task<Motorcycle?> GetByPlateAsync(string plate)
    {
        return await context.Motorcycles.FirstOrDefaultAsync(x => x.LicensePlate == plate);
    }

    public async Task UpdateAsync(Motorcycle motorcycle)
    {
        context.Motorcycles.Update(motorcycle);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        await context.Motorcycles
            .Where(x => x.Id == id)
            .ExecuteDeleteAsync();
    }

    public async Task<Motorcycle?> GetByIdAsync(Guid id)
    {
        return await context.Motorcycles.FindAsync(id);
    }
}