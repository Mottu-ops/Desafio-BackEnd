using MottuRental.Domain.Entities;
namespace MottuRental.Domain.Repositories
{
    public interface IMotorcycleRepository
    {
        Task AddAsync(Motorcycle motorcycle);
        Task<Motorcycle?> GetByPlateAsync(string plate);
        Task UpdateAsync(Motorcycle motorcycle);
        Task DeleteAsync(Guid id);
        Task<bool> ExistsPlateAsync(string plate);
    }
}
