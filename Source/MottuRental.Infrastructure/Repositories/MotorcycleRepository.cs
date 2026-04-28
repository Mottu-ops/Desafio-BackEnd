using Dapper;
using Microsoft.EntityFrameworkCore;
using MottuRental.Domain.Entities;
using MottuRental.Domain.Repositories;
using MottuRental.Infrastructure.Context;
using System.Data;

namespace MottuRental.Infrastructure.Repositories;

public class MotorcycleRepository(ApplicationDbContext context, IDbConnection dbConnection) : IMotorcycleRepository
{
    public async Task AddAsync(Motorcycle motorcycle)
    {
        await context.Motorcycles.AddAsync(motorcycle);
        await context.SaveChangesAsync();
    }

    public async Task<bool> ExistsPlateAsync(string plate)
    {
        // Busca O(1) via Dapper
        const string sql = "SELECT 1 FROM Motorcycles WHERE LicensePlate = @Plate LIMIT 1";
        var result = await dbConnection.ExecuteScalarAsync<int?>(sql, new { Plate = plate });
        return result.HasValue;
    }

    public async Task<Motorcycle?> GetByPlateAsync(string plate)
    {
        // Utilizando EF Core para manter o rastreamento da entidade se necessário
        return await context.Motorcycles.FirstOrDefaultAsync(x => x.LicensePlate == plate);
    }

    public async Task UpdateAsync(Motorcycle motorcycle)
    {
        context.Motorcycles.Update(motorcycle);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var bike = await context.Motorcycles.FindAsync(id);
        if (bike != null)
        {
            context.Motorcycles.Remove(bike);
            await context.SaveChangesAsync();
        }
    }
}