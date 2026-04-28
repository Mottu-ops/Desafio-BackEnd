using MediatR;
using MottuRental.Application.DTOs;
namespace MottuRental.Application.Queries.Motorcycles
{
    public record GetMotorcycleByPlateQuery(string Plate) : IRequest<MotorcycleResponse?>;
}
