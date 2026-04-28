using MediatR;
namespace MottuRental.Application.Commands.Motorcycles
{
    public record DeleteMotorcycleCommand(Guid Id) : IRequest;
}
