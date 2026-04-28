using MottuRental.Application.DTOs;
using MottuRental.Domain.Entities;
namespace MottuRental.Application.Mappings
{
    public static class MotorcycleMappingExtensions
    {
        public static MotorcycleResponse ToResponse(this Motorcycle motorcycle)
        {
            return new MotorcycleResponse(
                motorcycle.Id,
                motorcycle.Year,
                motorcycle.Model,
                motorcycle.LicensePlate
            );
        }
    }
}
