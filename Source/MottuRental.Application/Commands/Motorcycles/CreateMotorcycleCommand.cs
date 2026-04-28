using MediatR;
using MottuRental.Application.DTOs;
namespace MottuRental.Application.Commands.Motorcycles
{
    public record CreateMotorcycleCommand(
        int Year,
        string Model,
        string LicensePlate) : IRequest<MotorcycleResponse>;
}
